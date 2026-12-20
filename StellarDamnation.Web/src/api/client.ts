import { getWeatherForecast } from './generated/sdk.gen';
import type { WeatherForecast } from './generated/types.gen';

export async function fetchWeatherForecasts(): Promise<WeatherForecast[]> {
  try {
    const response = await getWeatherForecast();
    return response.data || [];
  } catch (error) {
    console.error('Failed to fetch weather forecasts:', error);
    throw error;
  }
}