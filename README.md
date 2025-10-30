# 🌤 Wellington Weather Checker

A full-stack weather-checking application built with **.NET 8 Web API** and **React (Vite + TypeScript)**.  
It uses the **OpenWeatherMap API** to display the current temperature, wind speed, weather condition,  
and a helpful recommendation on what to wear before heading out into Wellington’s famously unpredictable weather.

---

## 🧩 Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Backend (API)](#backend-api)
4. [Frontend (React App)](#frontend-react-app)
5. [Installation And Setup](#installation-and-setup)
6. [Running the App](#running-the-app)
7. [Testing](#testing)
8. [Design Decisions](#design-decisions)
9. [Enhancements And Future Improvements](#enhancements-and-future-improvements)
10. [Project Structure](#project-structure)
11. [License](#license)

---

<a name="overview"></a>
## 🧠 Overview

The goal of this assessment was to build a small, real-world, cleanly architected application that:

- Accepts a GET request to `/Weather?lat={latitude}&lon={longitude}`
- Fetches **live weather data** from OpenWeatherMap
- Returns:
  - Current temperature (°C)
  - Wind speed (km/h)
  - Weather condition (Sunny, Windy, Rainy, or Snowing)
  - Recommendation phrase (e.g. “Don’t forget the umbrella.”)
- Returns a **503 error every fifth request** to simulate upstream failure
- Includes **unit tests**
- Includes an optional **React frontend** to consume the API

---

<a name="architecture"></a>
## 🧱 Architecture

WeatherCheck (solution)  
│  
├── `WeatherCheck.Api` # .NET 8 Web API  
│ ├── Controllers  
│ ├── Services  
│ ├── Models  
│ ├── Tests  
│ └── `Program.cs`  
│  
└── `weather-ui` # React + Vite + TypeScript frontend  
  ├── src/  
  ├── components/  
  └── `App.tsx`

---

<a name="backend-api"></a>
## ☁️ Backend (API)

### Tech Stack
- **.NET 8 Web API**
- `HttpClient` for external API calls
- `xUnit` for unit testing
- **Swagger** for API documentation
- Dependency Injection and Configuration

### Features

| Feature | Description |
|---|---|
| `/Weather?lat=&lon=` | Fetches current weather from OpenWeatherMap |
| Temperature & Wind Speed | Converts temperature to °C and wind to km/h |
| Condition mapping | Simplifies OpenWeatherMap condition → Sunny/Windy/Rainy/Snowing |
| Recommendation | Returns a helpful message based on rules |
| Failure simulation | Every 5th request returns `503 Service Unavailable` |
| Tests | Covers success and error paths (incl. simulated failures) |
| Configuration | `OPENWEATHER_API_KEY` loaded from environment variables |

### Example API Response

```json
{
  "temperatureC": 18.5,
  "windSpeedKph": 25.7,
  "condition": "Windy",
  "recommendation": "Dress comfortably"
}
````````

---

<a name="frontend-react-app"></a>
## 💻 Frontend (React App)

### Tech Stack
- React 19 + TypeScript
- Vite 7
- Fetch API
- Vite Proxy for local API calls
- TailwindCSS (optional styling)

### Features
- Live weather query using hardcoded Wellington coordinates (`lat=41.2865`, `lon=174.7762`)
- Displays temperature, wind speed, weather condition, recommendation
- Error handling for `503` and network errors
- Auto-proxy setup to avoid manual `.env` during local development

---

<a name="installation-and-setup"></a>
## ⚙️ Installation And Setup

1. Clone the repository:
	- After cloning, navigate into the project directory:
   ```bash
   cd weather-check
   ```


2. Setup the .NET API:
   ```bash
   cd WeatherCheck.Api
   dotnet restore
   ```

3. Add your OpenWeatherMap API key:

	```bash
	dotnet user-secrets set "OpenWeatherApiKey" "your_api_key_here"
	```
	
	- This will store the key securely on your local machine without committing it to Git.
	- Make sure you replace "your_api_key_here" with your actual OpenWeatherMap API key.
	- This method ensures that the key is securely stored and available for the .NET API, without needing to push it to version control.

4. (Optional) Trust local HTTPS certificate (first time only):
   ```bash
   dotnet dev-certs https --trust
   ```


5. Setup the React app:
   ```bash
   cd ../weather-ui
   npm install
   ```


Notes:
- The API expects `OPENWEATHER_API_KEY` to be available in environment variables or app configuration.
- The API Swagger UI typically runs at `https://localhost:7139/swagger` when the API is started locally.

---

<a name="running-the-app"></a>
### ▶️ Running the App

1. Start the .NET API:
   ```bash
   cd WeatherCheck.Api
   dotnet run
   ```


2. Start the React app:
   ```bash
   cd ../weather-ui
   npm run dev
   ```


3. Open the frontend:
- `http://localhost:5173`

You should see something like:
- 🌡 Temperature: 18°C
- 💨 Wind Speed: 25 km/h
- ☁️ Condition: Windy
- 🧥 Dress comfortably

---

<a name="testing"></a>
## 🧪 Testing

### Backend Tests
- Located in `/WeatherCheck.Api.Tests`

Run tests:
````````
dotnet test
````````

Coverage includes:
- ✅ Successful API call (mocked)
- ✅ Temperature & wind unit conversion
- ✅ Recommendation rule coverage
- ✅ Every 5th request returns 503

---

<a name="design-decisions"></a>
## 🧭 Design Decisions

| Area | Decision | Reason |
|---|---|---|
| .NET 8 minimal API | Used for simplicity and clarity | Reduces boilerplate, faster to prototype |
| `HttpClientFactory` | Used for external calls | Improves performance & testability |
| Service layer abstraction | `IWeatherService` + implementation | Clean architecture separation |
| Simulated failures | Simple static counter | Easy to control for deterministic testing |
| Frontend proxy | `/Weather` → `https://localhost:7139` | Avoids CORS, simplifies local setup |
| TypeScript React | Strong typing and modern DX | Safer and easier for teams |
| Vite | Lightweight bundler for React | Fast local development |

---

<a name="enhancements-and-future-improvements"></a>
## 🚀 Enhancements And Future Improvements

If more time were available, improvements could include:

- More robust error handling (specific messages for 503, timeouts, invalid responses).
- Frontend input for coordinates to allow searching any location.
- Weather icons and animations using `react-icons` or custom SVGs.
- Caching layer in API (e.g., `MemoryCache`) to reduce API calls.
- Rate limiting to protect the API key.
- Test coverage reports with `coverlet` or GitHub Actions.
- CI/CD pipeline via GitHub Actions.
- Dockerization of API and frontend for easier sharing.
- Production `.env` support (`VITE_API_BASE_URL`).

---

<a name="project-structure"></a>
## 📂 Project Structure

````````
WeatherCheck/
│
├── WeatherCheck.Api/
│ ├── Controllers/
│ │ └── WeatherController.cs
│ ├── Services/
│ │ ├── IWeatherService.cs
│ │ └── WeatherService.cs
│ ├── Models/
│ │ └── WeatherResponse.cs
│ ├── Program.cs
│ └── WeatherCheck.Api.csproj
│
├── weather-ui/
│ ├── src/
│ │ ├── App.tsx
│ │ ├── components/
│ │ └── styles/
│ ├── vite.config.ts
│ ├── index.html
│ ├── package.json
│ └── tsconfig.json
│
└── README.md
````````

---

<a name="license"></a>
# 🧾 License

This project is for technical assessment purposes only.  
API data provided by OpenWeatherMap.

**Author:** Deepak Xavier  
**Date:** October 2025  
**Tech Stack:** .NET 8 · React 19 · TypeScript · Vite · OpenWeatherMap API