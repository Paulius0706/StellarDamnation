// Configures the generated API client. Imported once from main.tsx so the
// setup runs on every page, regardless of which components are loaded.
import { client } from './generated/client.gen';

// Point the generated client at the API. VITE_API_URL comes from
// .env.development (absolute URL; CORS is enabled on the API).
client.setConfig({ baseUrl: import.meta.env.VITE_API_URL });