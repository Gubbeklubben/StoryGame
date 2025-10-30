import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './site.css'
import './site.retro.css'
import './loader.css'
import App from './App.tsx'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
