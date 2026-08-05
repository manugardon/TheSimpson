using System.Text.Json.Serialization;

namespace TheSimpsonApp;

public class Character
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("age")]
    public int? Age { get; set; }

    [JsonPropertyName("birthdate")]
    public string? Birthdate { get; set; }

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    [JsonPropertyName("occupation")]
    public string? Occupation { get; set; }

    [JsonPropertyName("portrait_path")]
    public string? PortraitPath { get; set; }

    [JsonPropertyName("phrases")]
    public List<string> Phrases { get; set; } = new();

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    // Propiedad calculada para mostrar las frases como una sola cadena en el DataGridView
    [JsonIgnore]
    public string PhrasesString => Phrases != null && Phrases.Count > 0 
        ? string.Join(", ", Phrases) 
        : string.Empty;
}
