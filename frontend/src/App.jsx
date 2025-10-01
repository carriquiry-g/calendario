import { useState, useEffect } from "react";
import "./App.css";

function App() {
  const [status, setStatus] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetchStatus();
    const interval = setInterval(fetchStatus, 60000);
    return () => clearInterval(interval);
  }, []);

  const fetchStatus = async () => {
    try {
      const apiUrl = import.meta.env.VITE_API_URL || "/api";
      const response = await fetch(`${apiUrl}/status`);
      if (!response.ok) {
        throw new Error("Error al obtener el estado");
      }
      const data = await response.json();
      setStatus(data);
      setError(null);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const getIndicatorClass = () => {
    if (!status) return "indicator-gray";
    switch (status.colorIndicator) {
      case "green":
        return "indicator-green";
      case "yellow":
        return "indicator-yellow";
      default:
        return "indicator-gray";
    }
  };

  const getCurrentTime = () => {
    const now = new Date();
    return now.toLocaleTimeString("es-ES", {
      hour: "2-digit",
      minute: "2-digit",
      hour12: false,
    });
  };

  const getCurrentDate = () => {
    const now = new Date();
    return now.toLocaleDateString("es-ES", {
      weekday: "long",
      year: "numeric",
      month: "long",
      day: "numeric",
    });
  };

  if (loading) {
    return (
      <div className="app">
        <div className="container">
          <div className="loading">Cargando...</div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="app">
        <div className="container">
          <div className="error">
            <h2>Error</h2>
            <p>{error}</p>
            <p className="note">
              Por favor, recarga la página o verifica la conexión
            </p>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="app">
      <div className="container">
        <div className="header">
          <h1>Estado de Gaston</h1>
          <div className="time-info">
            <div className="current-time">{getCurrentTime()}</div>
            <div className="current-date">{getCurrentDate()}</div>
          </div>
        </div>

        {status && !status.calendarAvailable && (
          <div className="calendar-warning">
            ⚠️ El calendario no está disponible en este momento. Es posible que
            necesite configurarse la conexión con Google Calendar.
          </div>
        )}

        <div className="status-card">
          <div className={`indicator ${getIndicatorClass()}`}></div>

          <div className="status-content">
            <h2 className="status-message">{status?.message}</h2>

            {status?.workSchedule && (
              <p className="work-schedule">{status.workSchedule}</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}

export default App;
