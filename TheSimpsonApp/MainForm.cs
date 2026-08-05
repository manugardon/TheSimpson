using System.Diagnostics;
using SixLabors.ImageSharp;
using Image = System.Drawing.Image;

namespace TheSimpsonApp;

public partial class MainForm : Form
{
    private readonly SimpsonApiClient _apiClient;
    private List<Character> _allCharacters = new();

    public MainForm()
    {
        InitializeComponent();
        _apiClient = new SimpsonApiClient();
        ConfigureDataGridView();
    }

    private void ConfigureDataGridView()
    {
        dgvCharacters.AutoGenerateColumns = false;
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Nombre", Width = 150 });
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Age", HeaderText = "Edad", Width = 60 });
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Gender", HeaderText = "Género", Width = 80 });
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Occupation", HeaderText = "Ocupación", Width = 180 });
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Estado", Width = 80 });
        dgvCharacters.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PhrasesString", HeaderText = "Frases", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        // 1. Abrir la página web de la API de forma automática
        try
        {
            Process.Start(new ProcessStartInfo("https://thesimpsonsapi.com/") { UseShellExecute = true });
        }
        catch
        {
            // Ignorar errores del navegador
        }

        // 2. Cargar los personajes desde la API en segundo plano
        await LoadApiDataAsync();
    }

    private async Task LoadApiDataAsync()
    {
        txtSearch.Enabled = false;
        btnSearch.Enabled = false;
        lblStatus.Text = "Conectando con la API y cargando personajes...";

        try
        {
            var progress = new Progress<int>(page =>
            {
                lblStatus.Text = $"Cargando personajes... página {page} procesada.";
            });

            _allCharacters = await _apiClient.GetAllCharactersAsync(progress);

            if (_allCharacters.Count == 0)
            {
                MessageBox.Show("No se pudieron obtener los datos de la API. Verifique su conexión.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error al cargar los datos.";
            }
            else
            {
                lblStatus.Text = $"Listo. {_allCharacters.Count} personajes cargados.";
                dgvCharacters.DataSource = _allCharacters;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ocurrió un error al cargar los datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblStatus.Text = "Error de conexión.";
        }
        finally
        {
            txtSearch.Enabled = true;
            btnSearch.Enabled = true;
        }
    }

    private void BtnSearch_Click(object sender, EventArgs e)
    {
        string searchText = txtSearch.Text.Trim();

        if (string.IsNullOrEmpty(searchText))
        {
            MessageBox.Show("Por favor, ingrese el nombre de un personaje antes de buscar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var filteredList = _allCharacters
            .Where(c => c.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (filteredList.Count == 0)
        {
            MessageBox.Show("No se encontraron personajes que coincidan con la búsqueda.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        dgvCharacters.DataSource = filteredList;
    }

    private async void DgvCharacters_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvCharacters.CurrentRow?.DataBoundItem is Character selectedCharacter)
        {
            if (!string.IsNullOrEmpty(selectedCharacter.PortraitPath))
            {
                try
                {
                    string imageUrl = $"https://cdn.thesimpsonsapi.com/500{selectedCharacter.PortraitPath}";
                    using var client = new HttpClient();
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                    byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
                    using var ms = new MemoryStream(imageBytes);

                    // Decodificar la imagen WebP usando ImageSharp y convertirla a PNG
                    using var image = SixLabors.ImageSharp.Image.Load(ms);
                    using var pngStream = new MemoryStream();
                    image.SaveAsPng(pngStream);
                    pngStream.Position = 0;

                    pbCharacter.Image = Image.FromStream(pngStream);
                }
                catch
                {
                    pbCharacter.Image = null;
                }
            }
            else
            {
                pbCharacter.Image = null;
            }
        }
        else
        {
            pbCharacter.Image = null;
        }
    }
}
