import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom';
import 'bootstrap/dist/css/bootstrap.min.css';
import 'bootstrap/dist/js/bootstrap.bundle.min.js';
import 'bootstrap-icons/font/bootstrap-icons.css';
import './js/site.js'
// import './js/edit-story-act.js'
import './site.css'
import './site.retro.css'
import App from './App.tsx'
import { AuthProvider } from './auth/AuthContext';
import { LoaderProvider } from './loader/LoaderContext';
import RouteChangeHandler from './loader/RouteChangeHandler';

createRoot(document.getElementById('root')!).render(
    <StrictMode>
        <AuthProvider>
            <BrowserRouter>
                <LoaderProvider>
                    {/* null-render component that hides the loader on SPA route changes */}
                    <RouteChangeHandler />
                    <App />
                </LoaderProvider>
            </BrowserRouter>
        </AuthProvider>
    </StrictMode>,
)
