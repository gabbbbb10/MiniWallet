import { readFileSync } from 'node:fs'
import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig(({ mode, command }) => {
  const env = loadEnv(mode, process.cwd(), '')

  const https = command === 'serve' && env.DEV_HTTPS === 'true'
    ? {
        cert: readFileSync(env.DEV_HTTPS_CERT || '.certs/localhost.pem'),
        key: readFileSync(env.DEV_HTTPS_KEY || '.certs/localhost-key.pem'),
      }
    : undefined

  return {
    plugins: [react(), tailwindcss()],
    envPrefix: ['REACT_APP_', 'VITE_'],
    server: {
      host: 'localhost',
      port: 5173,
      strictPort: true,
      https,
      proxy: {
        '/users-api': {
          target: 'http://users-api:8080',
          rewrite: path => path.replace(/^\/users-api/, ''),
        },
        '/wallet-api': {
          target: 'http://wallet-api:8080',
          rewrite: path => path.replace(/^\/wallet-api/, ''),
        },
      },
    },
  }
})