export function validateUsername(username: string): string | null {
    if (!username || username.trim().length === 0) return 'Username is required.';
    const maxLen = 32;
    if (username.length > maxLen) return `Username must be at most ${maxLen} characters.`;
    return null;
}

export function validateEmail(email: string): string | null {
    if (!email || email.trim().length === 0) return 'Email is required.';
    // lightweight validation for an exam-MVP
    if (!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email)) return 'Enter a valid email address.';
    return null;
}

export function validatePassword(password: string): string | null {
    const minLen = 6;
    if (!password || password.trim().length === 0) return 'Password is required.';
    if (password.length < minLen) return `Password must be at least ${minLen} characters.`;
    if (!/[A-Z]/.test(password)) return 'Password must contain at least one uppercase letter (A-Z).';
    if (!/[a-z]/.test(password)) return 'Password must contain at least one lowercase letter (a-z).';
    if (!/\d/.test(password)) return 'Password must contain at least one digit (0-9).';
    if (!/[^a-zA-Z0-9]/.test(password)) return 'Password must contain at least one non-alphanumeric character (e.g. !@#$%).';
    return null;
}

export function validateUserRegistration(values: { username?: string; email?: string; password?: string }) {
    const errors: { username?: string; email?: string; password?: string } = {};
    const uErr = validateUsername(values.username ?? '');
    if (uErr) errors.username = uErr;
    const eErr = validateEmail(values.email ?? '');
    if (eErr) errors.email = eErr;
    const pErr = validatePassword(values.password ?? '');
    if (pErr) errors.password = pErr;
    return errors;
}

export function validateUserLogin(values: { username?: string; password?: string }) {
    const errors: { username?: string; password?: string } = {};
    const uErr = validateUsername(values.username ?? '');
    if (uErr) errors.username = uErr;
    const pErr = validatePassword(values.password ?? '');
    if (pErr) errors.password = pErr;
    return errors;
}