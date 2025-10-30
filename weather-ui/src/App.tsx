import { useEffect, useState } from "react";

interface WeatherResponse {
  temperatureC: number;
  windKph: number;
  condition: string;
  recommendation: string;
}

export default function App() {
  const [lat, setLat] = useState("-41.2924"); // Wellington default
  const [lon, setLon] = useState("174.7787");
  const [weather, setWeather] = useState<WeatherResponse | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const fetchWeather = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await fetch(`/Weather?lat=${lat}&lon=${lon}`);

      if (!response.ok) {
        throw new Error(`Server responded with ${response.status}`);
      }

      const data = await response.json();
      console.log(data);
      setWeather(data);
    } catch (err: any) {
      setError(err.message || "Failed to fetch weather");
      setWeather(null);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchWeather();
  }, []);

  return (
    <div style={styles.container}>
      <h1 style={styles.heading}>🌦 Wellington Weather Check</h1>

      <div style={styles.inputContainer}>
        <label>
          Latitude:{" "}
          <input
            style={styles.input}
            value={lat}
            onChange={(e) => setLat(e.target.value)}
          />
        </label>
        <label>
          Longitude:{" "}
          <input
            style={styles.input}
            value={lon}
            onChange={(e) => setLon(e.target.value)}
          />
        </label>
        <button style={styles.button} onClick={fetchWeather} disabled={loading}>
          {loading ? "Loading..." : "Get Weather"}
        </button>
      </div>

      {error && <p style={styles.error}>❌ {error}</p>}

      {weather && (
        <div style={styles.card}>
          <p>🌡 Temperature: {weather.temperatureC} °C</p>
          <p>💨 Wind Speed: {weather.windKph} km/h</p>
          <p>☁️ Condition: {weather.condition}</p>
          <p style={styles.recommendation}>🧥 {weather.recommendation}</p>
        </div>
      )}
    </div>
  );
}

const styles: Record<string, React.CSSProperties> = {
  container: {
    fontFamily: "system-ui, sans-serif",
    display: "flex",
    flexDirection: "column",
    alignItems: "center",
    padding: "2rem",
    color: "#222",
  },
  heading: {
    fontSize: "2rem",
    marginBottom: "1rem",
  },
  inputContainer: {
    display: "flex",
    flexDirection: "column",
    gap: "0.5rem",
    marginBottom: "1rem",
    alignItems: "flex-start",
  },
  input: {
    marginLeft: "0.5rem",
    padding: "0.4rem",
    borderRadius: "5px",
    border: "1px solid #ccc",
  },
  button: {
    marginTop: "0.5rem",
    padding: "0.6rem 1rem",
    background: "#0078d7",
    color: "white",
    border: "none",
    borderRadius: "5px",
    cursor: "pointer",
  },
  error: {
    color: "red",
    marginTop: "1rem",
  },
  card: {
    background: "#f7f9fb",
    padding: "1.5rem",
    borderRadius: "10px",
    boxShadow: "0 2px 6px rgba(0,0,0,0.1)",
    marginTop: "1rem",
  },
  recommendation: {
    fontWeight: "bold",
    marginTop: "1rem",
    fontSize: "1.1rem",
  },
};
