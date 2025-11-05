import type { LoginDto, RegisterDto } from '../types/auth';
import apiFetch from '../utils/apiFetch';

const API_URL = import.meta.env.VITE_API_URL || '';
const FORCE_MOCK = ((import.meta.env.VITE_FORCE_MOCK ?? '') as string).toLowerCase() === 'true';

// Falske tokens for testing uten backend
const FAKE_ADMIN_TOKEN =
    'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJGYWtlQWRtaW4iLCJlbWFpbCI6ImFkbWluQHRlc3QuY29tIiwicm9sZSI6IkFkbWluIiwiZXhwIjoxODkzNDU2MDAwfQ.fake-signature';
const FAKE_USER_TOKEN =
    'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJGYWtlVXNlciIsImVtYWlsIjoidXNlckB0ZXN0LmNvbSIsInJvbGUiOiJVc2VyIiwiZXhwIjoxODkzNDU2MDAwfQ.fake-signature';

// If API_URL is not configured, keep mock behavior for local dev.
export async function login(credentials: LoginDto): Promise<{ token: string }> {
        if (!API_URL || FORCE_MOCK) {
        console.log('--- MOCK LOGIN ---');
        console.log('Brukernavn:', credentials.username);

        return new Promise((resolve, reject) => {
            setTimeout(() => {
                if (credentials.username.toLowerCase() === 'admin') {
                    resolve({ token: FAKE_ADMIN_TOKEN });
                } else if (credentials.username) {
                    resolve({ token: FAKE_USER_TOKEN });
                } else {
                    reject(new Error('Brukernavn kan ikke være tomt.'));
                }
            }, 1000);
        });
    }

    // Real login using apiFetch
    return apiFetch(`${API_URL}/api/Auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(credentials),
    });
}

export async function register(userData: RegisterDto): Promise<void> {
        if (!API_URL || FORCE_MOCK) {
        console.log('--- MOCK REGISTER ---');
        return new Promise((resolve, reject) => {
            setTimeout(() => {
                if (!userData.username || !userData.email || !userData.password) {
                    reject(new Error('Alle felter er påkrevd.'));
                } else if (userData.email && !userData.email.includes('@')) {
                    reject(new Error('Ugyldig e-postadresse.'));
                } else {
                    resolve();
                }
            }, 1000);
        });
    }

    // Real register using apiFetch
    await apiFetch(`${API_URL}/api/Auth/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(userData),
    });
}
