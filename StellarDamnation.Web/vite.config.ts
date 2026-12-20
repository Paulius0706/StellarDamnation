import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Single source of truth for the dev port. Aspire passes it via VITE_PORT.
export const DEV_PORT = 5173;

// https://vite.dev/config/
export default defineConfig(() => {
  const port = Number(process.env.VITE_PORT) || DEV_PORT;

  return {
    plugins: [react()],
    server: {
      // Fixed port so .env.development (VITE_API_URL) and bookmarks keep working
      // across restarts. strictPort fails fast instead of silently picking a
      // new port if it's taken.
      port,
      strictPort: true,
    },
  };
})
