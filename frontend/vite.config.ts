import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Under utveckling skickas /api vidare till .NET-API:t.
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5135',
    },
  },
})
