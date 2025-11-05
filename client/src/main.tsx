import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom';
import 'bootstrap/dist/css/bootstrap.min.css';
import 'bootstrap/dist/js/bootstrap.bundle.min.js';
import 'bootstrap-icons/font/bootstrap-icons.css';
// Make jQuery available globally for any legacy scripts that expect window.$ / window.jQuery
import $ from 'jquery';
(window as any).$ = $;
(window as any).jQuery = $;
import './site.css'
import './site.retro.css'
import './loader.css'
import App from './App.tsx'
import { AuthProvider } from './auth/AuthContext';

createRoot(document.getElementById('root')!).render(
    <StrictMode>
        <AuthProvider>
            <BrowserRouter>
                <App />
            </BrowserRouter>
        </AuthProvider>
    </StrictMode>,
)
