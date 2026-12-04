using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Practica8_Clima_AnderssonBeltre.Helpers;
using Practica8_Clima_AnderssonBeltre.Models;

namespace Practica8_Clima_AnderssonBeltre.ViewModels
{
    public class ClimaViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly HttpClient httpClient;
        private const string API_KEY = "6bd87107f07f4b75a079807e174d0cce";
        private const string BASE_URL = "https://api.openweathermap.org/data/2.5/weather";

        // Propiedad para la ciudad a buscar
        private string ciudadBusqueda;
        public string CiudadBusqueda
        {
            get => ciudadBusqueda;
            set
            {
                ciudadBusqueda = value;
                OnPropertyChanged();
            }
        }

        // Indicador de carga
        private bool estaCargando;
        public bool EstaCargando
        {
            get => estaCargando;
            set
            {
                estaCargando = value;
                OnPropertyChanged();
            }
        }

        // Propiedades para mostrar los datos
        private string nombreCiudad;
        public string NombreCiudad
        {
            get => nombreCiudad;
            set
            {
                nombreCiudad = value;
                OnPropertyChanged();
            }
        }

        private string temperatura;
        public string Temperatura
        {
            get => temperatura;
            set
            {
                temperatura = value;
                OnPropertyChanged();
            }
        }

        private string sensacionTermica;
        public string SensacionTermica
        {
            get => sensacionTermica;
            set
            {
                sensacionTermica = value;
                OnPropertyChanged();
            }
        }

        private string descripcion;
        public string Descripcion
        {
            get => descripcion;
            set
            {
                descripcion = value;
                OnPropertyChanged();
            }
        }

        private string humedad;
        public string Humedad
        {
            get => humedad;
            set
            {
                humedad = value;
                OnPropertyChanged();
            }
        }

        private string velocidadViento;
        public string VelocidadViento
        {
            get => velocidadViento;
            set
            {
                velocidadViento = value;
                OnPropertyChanged();
            }
        }

        // BONUS: Historial de las últimas 5 búsquedas
        public ObservableCollection<string> Historial { get; set; }

        // Command para buscar
        public ICommand BuscarClimaCommand { get; set; }

        public ClimaViewModel()
        {
            httpClient = new HttpClient();
            Historial = new ObservableCollection<string>();
            BuscarClimaCommand = new RelayCommand(async () => await BuscarClima());
        }

        private Page ObtenerPaginaActual()
        {
            return Application.Current?.MainPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;
        }

        private async Task BuscarClima()
        {
            var pagina = ObtenerPaginaActual();

            if (string.IsNullOrWhiteSpace(CiudadBusqueda))
            {
                if (pagina != null)
                {
                    await pagina.DisplayAlert("Error", "Por favor ingresa una ciudad", "OK");
                }
                return;
            }

            EstaCargando = true;

            try
            {
                // Pausa breve para poder tomar la Captura 5 (ActivityIndicator girando)
                await Task.Delay(1200);

                string ciudadCodificada = Uri.EscapeDataString(CiudadBusqueda.Trim());
                string url = $"{BASE_URL}?q={ciudadCodificada}&appid={API_KEY}&units=metric&lang=es";

                var response = await httpClient.GetFromJsonAsync<WeatherResponse>(url);

                if (response != null)
                {
                    NombreCiudad = response.CityName;
                    Temperatura = $"{response.Main.Temperature:F1}°C";
                    SensacionTermica = $"Sensación: {response.Main.FeelsLike:F1}°C";
                    Descripcion = response.Weather != null && response.Weather.Count > 0
                        ? response.Weather[0].Description
                        : "";
                    Humedad = $"Humedad: {response.Main.Humidity}%";
                    VelocidadViento = $"Viento: {response.Wind.Speed} m/s";

                    // BONUS: Agregar al historial y limitar a 5 elementos
                    string entrada = $"{response.CityName}: {response.Main.Temperature:F1}°C - {Descripcion}";
                    Historial.Insert(0, entrada);

                    if (Historial.Count > 5)
                    {
                        Historial.RemoveAt(5);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                if (pagina != null)
                {
                    await pagina.DisplayAlert(
                        "Error de Red",
                        $"No se pudo conectar a la API: {ex.Message}",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                if (pagina != null)
                {
                    await pagina.DisplayAlert(
                        "Error",
                        $"Ocurrió un error: {ex.Message}",
                        "OK");
                }
            }
            finally
            {
                EstaCargando = false;
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}