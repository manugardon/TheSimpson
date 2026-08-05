using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace TheSimpsonApp;

public class SimpsonApiClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://thesimpsonsapi.com/api/characters";
    private readonly string _cacheFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "characters_cache.json");

    public SimpsonApiClient()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(15);
    }

    public async Task<List<Character>> GetAllCharactersAsync(IProgress<int>? progress = null)
    {
        // Intentar cargar desde el caché local para iniciar de forma instantánea
        if (File.Exists(_cacheFilePath))
        {
            try
            {
                using var stream = File.OpenRead(_cacheFilePath);
                var cached = await System.Text.Json.JsonSerializer.DeserializeAsync<List<Character>>(stream);
                if (cached != null && cached.Count > 0)
                {
                    progress?.Report(60);
                    return cached;
                }
            }
            catch
            {
                // Si falla el caché, se descarga de nuevo
            }
        }

        var allCharacters = new List<Character>();
        
        var firstPage = await FetchPageAsync(1);
        if (firstPage == null || firstPage.Results == null)
        {
            return allCharacters;
        }

        allCharacters.AddRange(firstPage.Results);
        progress?.Report(1);

        int totalPages = firstPage.Pages;
        if (totalPages <= 1)
        {
            return allCharacters;
        }

        // Descargar las páginas restantes en paralelo con concurrencia limitada (máx 8 peticiones simultáneas)
        using var semaphore = new SemaphoreSlim(8);
        var tasks = new List<Task<ApiResponse?>>();

        int completedPages = 1;
        for (int page = 2; page <= totalPages; page++)
        {
            int currentPage = page;
            tasks.Add(Task.Run(async () =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var result = await FetchPageAsync(currentPage);
                    lock (allCharacters)
                    {
                        completedPages++;
                        progress?.Report(completedPages);
                    }
                    return result;
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }

        var pagesResults = await Task.WhenAll(tasks);

        foreach (var pageResult in pagesResults)
        {
            if (pageResult?.Results != null)
            {
                allCharacters.AddRange(pageResult.Results);
            }
        }

        var sortedCharacters = allCharacters.OrderBy(c => c.Id).ToList();

        if (sortedCharacters.Count > 0)
        {
            try
            {
                using var stream = File.Create(_cacheFilePath);
                await System.Text.Json.JsonSerializer.SerializeAsync(stream, sortedCharacters);
            }
            catch
            {
                // Ignorar errores al guardar caché
            }
        }

        return sortedCharacters;
    }

    private async Task<ApiResponse?> FetchPageAsync(int page)
    {
        try
        {
            string url = $"{BaseUrl}?page={page}";
            return await _httpClient.GetFromJsonAsync<ApiResponse>(url);
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        _httpClient.Dispose();
        GC.SuppressFinalize(this);
    }

    private class ApiResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("pages")]
        public int Pages { get; set; }

        [JsonPropertyName("next")]
        public string? Next { get; set; }

        [JsonPropertyName("results")]
        public List<Character> Results { get; set; } = new();
    }
}
