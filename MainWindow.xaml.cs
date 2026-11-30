using Microsoft.Extensions.Configuration;
using System.Windows;
using System.Windows.Input;
using System.Net.Http;
using System.Text.Json;
using System.Globalization;
using System.Net.Http.Json;

namespace WeatherApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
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
                CheckWeather();
            }
        }

        private void CheckWeather_Button_Click(object sender, RoutedEventArgs e)
        {
            CheckWeather();
        }

        private async void CheckWeather()
        {
            try
            {
                CityWeather_TextBlock.Visibility = Visibility.Visible;
                CityWeather_TextBlock.Text = "Loading...";
                string city = CityName_TextBox.Text;
                string url = $"https://api.openweathermap.org/geo/1.0/direct" + "$?q={Uri.EscapeDataString(city)}&limit=1&appid={apikey}";
                var places = await http.GetFromJsonAsync<List<GeoLocation>>(url);
                if (places == null || places.Count == 0)
                {
                    CityWeather_TextBlock.Text = "City not found";
                    return;
                }
                var mainCity = places[0];
            }
            catch
            {

            }

        }
    }
}