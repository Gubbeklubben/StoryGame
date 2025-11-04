import type { LoginDto, RegisterDto } from '../types/auth';

// const API_URL = import.meta.env.VITE_API_URL; // Uncomment når backend er klar

// Falske tokens for testing uten backend
const FAKE_ADMIN_TOKEN = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJGYWtlQWRtaW4iLCJlbWFpbCI6ImFkbWluQHRlc3QuY29tIiwicm9sZSI6IkFkbWluIiwiZXhwIjoxODkzNDU2MDAwfQ.fake-signature";
const FAKE_USER_TOKEN = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJGYWtlVXNlciIsImVtYWlsIjoidXNlckB0ZXN0LmNvbSIsInJvbGUiOiJVc2VyIiwiZXhwIjoxODkzNDU2MDAwfQ.fake-signature";

// MOCK LOGIN - Fjern denne når backend er klar
export async function login(credentials: LoginDto): Promise<{ token: string }> {
    console.log("--- MOCK LOGIN ---");
    console.log("Brukernavn:", credentials.username);

    return new Promise((resolve, reject) => {
        setTimeout(() => {
            // Logg inn som "admin" (uansett passord) for å få admin-token
            if (credentials.username.toLowerCase() === 'admin') {
                console.log("Returnerer FAKE ADMIN TOKEN");
                resolve({ token: FAKE_ADMIN_TOKEN });
            }
            // Logg inn som noe annet for å få bruker-token
            else if (credentials.username) {
                console.log("Returnerer FAKE USER TOKEN");
                resolve({ token: FAKE_USER_TOKEN });
            }
            // Kast feil hvis brukernavn er tomt
            else {
                console.log("Feil: Tomt brukernavn");
                reject(new Error("Brukernavn kan ikke være tomt."));
            }
        }, 1000); // 1 sekund forsinkelse
    });
}

// EKTE LOGIN - Bruk denne når backend er klar
// export async function login(credentials: LoginDto): Promise<{ token: string }> {
//     const response = await fetch(`${API_URL}/api/Auth/login`, {
//         method: 'POST',
//         headers: {
//             'Content-Type': 'application/json',
//         },
//         body: JSON.stringify(credentials),
//     });

//     if (!response.ok) {
//         throw new Error('Login failed');
//     }

//     return response.json();
// }

// MOCK REGISTER - Fjern denne når backend er klar
export async function register(userData: RegisterDto): Promise<void> {
    console.log("--- MOCK REGISTER ---");
    console.log("Registrerer bruker:", userData.username, userData.email);

    return new Promise((resolve, reject) => {
        setTimeout(() => {
            // Simuler validering
            if (!userData.username || !userData.email || !userData.password) {
                console.log("Feil: Mangler påkrevde felter");
                reject(new Error("Alle felter er påkrevd."));
            } else if (userData.email && !userData.email.includes('@')) {
                console.log("Feil: Ugyldig e-postadresse");
                reject(new Error("Ugyldig e-postadresse."));
            } else {
                console.log("Registrering vellykket!");
                resolve();
            }
        }, 1000); // 1 sekund forsinkelse
    });
}

//EKTE REGISTER - Bruk denne når backend er klar
// export async function register(userData: RegisterDto): Promise<void> {
//     const response = await fetch(`${API_URL}/api/Auth/register`, {
//         method: 'POST',
//         headers: {
//             'Content-Type': 'application/json',
//         },
//         body: JSON.stringify(userData),
//     });

//     if (!response.ok) {
//         let errorMsg = 'Registration failed';
//         try {
//             const errorData = await response.json();
//             if (errorData && errorData.errors) {
//                 errorMsg = Object.values(errorData.errors).flat().join(' ');
//             } else if (errorData && errorData.message) {
//                 errorMsg = errorData.message;
//             }
//         } catch {
//             // ignore JSON parse errors
//         }
//         throw new Error(errorMsg);
//     }
// }
