using Microsoft.Extensions.Configuration;
using System.Windows;
using System.Windows.Input;
using System.Net.Http;
using System.Globalization;
using System.Net.Http.Json;
using System.Windows.Controls;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient http = new HttpClient();
        private readonly string apiKey;
        public MainWindow()
        {
            InitializeComponent();

            var config = new ConfigurationBuilder().AddUserSecrets<MainWindow>().Build();
            apiKey = config["WeatherApi:Key"] ?? throw new Exception("Missing ApiKey");
        }

        private void CityName_TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                GetWeatherToList();
            }
        }

        private void CheckWeather_Button_Click(object sender, RoutedEventArgs e)
        {
            GetWeatherToList();
        }

        private async void GetWeatherToList()
        {
            try
            {
                TextBlockResult.Text = "Searching...";

                string geoUrl = $"https://api.openweathermap.org/geo/1.0/direct" +
                                $"?q={Uri.EscapeDataString(TextBoxCity.Text)}&limit=5&appid={apiKey}";

                var places = await http.GetFromJsonAsync<List<GeoLocation>>(geoUrl);

                if (places == null || places.Count == 0)
                {
                    TextBlockResult.Text = "City not found";
                    ListBoxPlaces.Visibility = Visibility.Collapsed;
                    return;
                }

                TextBlockResult.Text = "Select a place:";
                ListBoxPlaces.ItemsSource = places;
                ListBoxPlaces.Visibility = Visibility.Visible;
            }
            catch (HttpRequestException ex)
            {
                TextBlockResult.Text = $"Connection error: {ex.StatusCode}";
            }
        }
        private async void ListBoxPlaces_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListBoxPlaces.SelectedItem is GeoLocation place)
            {
                ListBoxPlaces.Visibility = Visibility.Collapsed;
                await ShowWeather(place);
            }
        }
        private async Task ShowWeather(GeoLocation place)
        {
            try
            {
                TextBlockResult.Text = "Loading...";

                string lat = place.Lat.ToString(CultureInfo.InvariantCulture);
                string lon = place.Lon.ToString(CultureInfo.InvariantCulture);

                string weatherUrl = $"https://api.openweathermap.org/data/2.5/weather" +
                                    $"?lat={lat}&lon={lon}&units=metric&lang=pl&appid={apiKey}";

                var weather = await http.GetFromJsonAsync<WeatherResponse>(weatherUrl);

                TextBlockResult.Text =
                    $"{place.DisplayName}\n" +
                    $"{weather!.Main.Temp:0.0} °C (feels like {weather.Main.FeelsLike:0.0} °C)\n" +
                    $"{weather.Weather[0].Description}\n" +
                    $"Humidity: {weather.Main.Humidity}%, wind: {weather.Wind.Speed} m/s";
            }
            catch (HttpRequestException ex)
            {
                TextBlockResult.Text = $"Connection error: {ex.StatusCode}";
            }
        }
    }
}