<div align="center">

# 🌦️ Práctica 8 — App del Clima con API REST (.NET MAUI)

**Consumo de la API REST de OpenWeatherMap con `HttpClient`, programación asíncrona (`async`/`await`), deserialización JSON y manejo de estados de carga**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![OpenWeatherMap](https://img.shields.io/badge/API-OpenWeatherMap-EB6E4B?style=for-the-badge&logo=icloud&logoColor=white)](https://openweathermap.org/api)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-arquitectura-y-flujo-de-datos) • [Flujo Asíncrono](#-flujo-de-consulta-a-la-api) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** para la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Permite consultar el clima en tiempo real por ciudad consumiendo la **API REST de OpenWeatherMap** mediante `HttpClient`, deserializando las respuestas JSON con `System.Text.Json` (`[JsonPropertyName]`), mostrando un indicador de carga (`ActivityIndicator`) y gestionando errores de red o ciudades inválidas con `try-catch`.

---

## 🧭 Arquitectura y Flujo de Datos

```mermaid
flowchart TD
    UI[MainPage.xaml<br/>Entry + Button + ActivityIndicator] -->|Evento / Command| CB[MainPage.xaml.cs / ViewModel]
    CB -->|Llamada async| SVC[WeatherService<br/>HttpClient + API Key]
    SVC -->|HTTP GET| API[(OpenWeatherMap<br/>REST API)]
    API -->|Respuesta JSON| SVC
    SVC -->|JsonSerializer.Deserialize| M[Models<br/>WeatherResponse / Main / Weather]
    M -->|Actualiza UI| UI
```

---

## ⚡ Flujo de Consulta a la API

Ciclo asíncrono al buscar el clima de una ciudad:

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as MainPage (XAML)
    participant SVC as WeatherService (HttpClient)
    participant API as OpenWeatherMap API

    Usuario->>UI: Ingresa ciudad y presiona Buscar
    UI->>UI: Activa ActivityIndicator (IsRunning = true)
    UI->>SVC: GetWeatherAsync(ciudad)
    SVC->>API: GET /data/2.5/weather?q={ciudad}&appid={API_KEY}&units=metric
    alt Respuesta 200 OK
        API-->>SVC: JSON con datos del clima
        SVC-->>UI: Objeto deserializado (WeatherResponse)
        UI->>UI: Muestra temperatura, humedad, descripción e historial
    else Error de red o ciudad no encontrada (try-catch)
        API-->>SVC: 404 / Excepción HTTP
        SVC-->>UI: Captura error y muestra alerta amigable
    end
    UI->>UI: Desactiva ActivityIndicator (IsRunning = false)
```

---

## 🧩 Componentes Implementados

| Componente | Responsabilidad |
| :--- | :--- |
| **Modelos JSON (`Models/`)** | Clases C# mapeadas con `[JsonPropertyName]` para deserializar temperatura, sensación térmica, humedad, viento y descripción del clima. |
| **Servicio HTTP (`Services/`)** | Encapsula `HttpClient`, construye la URL con la `API Key` de OpenWeatherMap y ejecuta peticiones asíncronas con `async`/`await`. |
| **Interfaz (`MainPage.xaml`)** | Buscador de ciudad, `ActivityIndicator` para feedback visual durante la latencia de red, tarjeta de resultados y soporte para historial de búsquedas. |
| **Manejo de Errores** | Bloques `try-catch` para capturar fallos de conectividad, `HttpRequestException` o ciudades inexistentes sin cerrar la aplicación. |

---

## 📁 Estructura del Proyecto

```text
Practica08_WeatherApp_AnderssonBeltre/
├── Models/                     # Clases de deserialización JSON ([JsonPropertyName])
├── Services/                   # Servicio HttpClient para OpenWeatherMap API
├── Platforms/                  # Configuración nativa (Android, iOS, Windows)
├── Resources/                  # Estilos, fuentes, colores e íconos
├── App.xaml / AppShell.xaml    # Configuración global y navegación
├── MainPage.xaml(.cs)          # Interfaz principal, ActivityIndicator y manejo de errores
└── MauiProgram.cs              # Configuración de la aplicación MAUI
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Una **API Key** gratuita de [OpenWeatherMap](https://openweathermap.org/api).
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico con conexión a internet.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/Practica08_WeatherApp_AnderssonBeltre.git](https://github.com/AnderssonBeltreMorillo/Practica08_WeatherApp_AnderssonBeltre.git)
   cd Practica08_WeatherApp_AnderssonBeltre
   ```
2. Abrir la solución `.sln` en **Visual Studio 2022**.
3. Colocar tu **API Key** de OpenWeatherMap en el servicio del clima.
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)