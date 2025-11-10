using LaivastoAPI.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace LaivastoMAUI
{
    public partial class MainPage : ContentPage
    {
        // Lista kaikista laivoista, jotka haetaan API:sta
        private ObservableCollection<Laiva>? laivaMode;

        public MainPage()
        {
            InitializeComponent();
            BuildGrid();
            LoadDataFromRestApi(); // ladataan heti käynnistyessä
        }

        private void BuildGrid()
        {
            GameGrid.RowDefinitions.Clear();
            GameGrid.ColumnDefinitions.Clear();
            GameGrid.Children.Clear();

            for (int i = 0; i < 10; i++)
                GameGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); 

            for (int j = 0; j < 10; j++)
                GameGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            for (int r = 0; r < 10; r++)
            {
                for (int c = 0; c < 10; c++)
                {
                    var btn = new Button
                    {
                        WidthRequest = 30,
                        HeightRequest = 30,
                        FontSize = 14,
                        CornerRadius = 6,
                        Padding = new Thickness(0),
                        Margin = new Thickness(0),
                        Text = string.Empty,
                        BackgroundColor = Colors.LightSkyBlue,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    };

                    btn.AutomationId = $"btn_{r}_{c}";
                    btn.Clicked += painettu_nappi;

                    GameGrid.Add(btn, c, r);
                }
            }
        }

        // Hakee kaikki laivat REST API:sta (Azure)
        public async void LoadDataFromRestApi()
        {
            try
            {
                txtInfo.Text = "Haetaan laivat Azuresta...";

                using var client = new HttpClient
                {
                    BaseAddress = new Uri("https://laivastoapi-gkhdftgjb5cncxh4.swedencentral-01.azurewebsites.net")
                };

                string json = await client.GetStringAsync("/api/laiva");

                var ienumLaivalists = JsonConvert.DeserializeObject<List<Laiva>>(json);
                laivaMode = new ObservableCollection<Laiva>(ienumLaivalists);

                txtInfo.Text = $"Laivat ladattu ({laivaMode.Count} kpl)";
            }
            catch (Exception ex)
            {
                txtInfo.Text = $"Virhe ladattaessa: {ex.Message}";
            }
        }

        // 🔹 Lähettää uuden laivan Azure API:in
        public async Task<bool> PostLaivaAsync(Laiva uusiLaiva)
        {
            try
            {
                using var client = new HttpClient
                {
                    BaseAddress = new Uri("https://laivastoapi-gkhdftgjb5cncxh4.swedencentral-01.azurewebsites.net")
                };

                string json = JsonConvert.SerializeObject(uusiLaiva);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("/api/laiva", content);

                if (response.IsSuccessStatusCode)
                {
                    txtInfo.Text = $"✅ Laiva lähetetty! (Row: {uusiLaiva.Row}, Col: {uusiLaiva.Col})";
                    return true;
                }
                else
                {
                    txtInfo.Text = $"❌ Virhe lähetyksessä: {response.StatusCode}";
                    return false;
                }
            }
            catch (Exception ex)
            {
                txtInfo.Text = $"⚠️ Poikkeus: {ex.Message}";
                return false;
            }
        }

        // Tarkistaa löytyykö laiva annetusta ruudusta
        private Laiva? GetLaivaAtPosition(int row, int col)
        {
            if (laivaMode == null)
                return null;

            return laivaMode.FirstOrDefault(l => l.Row == row && l.Col == col);
        }

        // Kun nappia painetaan ruudukossa
        private void painettu_nappi(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackgroundColor = Colors.IndianRed;
                btn.Text = "X";

                txtInfo.Text = $"Painettu: {btn.AutomationId}";

                var parts = btn.AutomationId.Split('_');
                int row = int.Parse(parts[1]);
                int col = int.Parse(parts[2]);

                var laivaAtPosition = GetLaivaAtPosition(row, col);
                if (laivaAtPosition != null)
                {
                    txtInfo.Text += $"\n💥 Osuma! Laiva ID: {laivaAtPosition.Id}, Koko: {laivaAtPosition.Koko}, Mode: {laivaAtPosition.Mode}";
                    btn.BackgroundColor = Colors.OrangeRed;
                }
                else
                {
                    txtInfo.Text += "\n🌊 Ohi.";
                }
            }
        }

        private async void AddTestLaiva_Clicked(object sender, EventArgs e) 
        {
            var testilaiva = new Laiva
            {
                Id = 0,     
                Koko = 2,
                Row = 5,
                Col = 6,
                Mode = 1
            };

            await PostLaivaAsync(testilaiva);
        }
    }
}