import { useState, useEffect } from 'react'
import heroImg from './assets/hero.png'
import reactLogo from './assets/react.svg'
import viteLogo from './assets/vite.svg'
import './App.css'
import { fetchWeatherForecasts } from './api/client'
import type { WeatherForecast } from './api/generated/types.gen'

function App() {
  const [count, setCount] = useState(0)
  const [weatherData, setWeatherData] = useState<WeatherForecast[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    async function loadData() {
      try {
        setLoading(true)
        const data = await fetchWeatherForecasts()
        setWeatherData(data)
        setError(null)
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load data')
      } finally {
        setLoading(false)
      }
    }

    loadData()
  }, [])

  return (
    <>
      <section id="center">
        <div className="hero">
          <img src={heroImg} className="base" width="170" height="179" alt="" />
          <img src={reactLogo} className="framework" alt="React logo" />
          <img src={viteLogo} className="vite" alt="Vite logo" />
        </div>
        <div>
          <h1>StellarDamnation</h1>
          <p>
            Edit <code>src/App.tsx</code> and save to test <code>HMR</code>
          </p>
        </div>
        <button
          type="button"
          className="counter"
          onClick={() => setCount((count) => count + 1)}
        >
          Count is {count}
        </button>
      </section>

      <div className="ticks"></div>

      <section id="next-steps">
        <div id="docs">
          <h2>Weather Forecast API</h2>
          {loading && <p>Loading weather data...</p>}
          {error && <p style={{ color: 'red' }}>Error: {error}</p>}
          {!loading && !error && weatherData.length > 0 && (
            <div>
              <p>Loaded {weatherData.length} weather forecasts:</p>
              <ul>
                {weatherData.map((forecast, index) => (
                  <li key={index}>
                    {forecast.date ?? 'n/a'}: {forecast.summary ?? 'n/a'} -{' '}
                    {forecast.temperatureC ?? 'n/a'}°C
                  </li>
                ))}
              </ul>
            </div>
          )}
          {!loading && !error && weatherData.length === 0 && (
            <p>No weather data available</p>
          )}
        </div>
      </section>

      <div className="ticks"></div>
      <section id="spacer"></section>
    </>
  )
}

export default App
