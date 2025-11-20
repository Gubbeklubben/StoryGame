import { useState } from 'react';
import type { FormEvent } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import * as authService from './AuthService';
import { validateUserRegistration } from './userValidator';
import PasswordHelp from './PasswordHelp';

export default function RegisterPage() {
    const [username, setUsername] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [fieldErrors, setFieldErrors] = useState<{ username?: string; email?: string; password?: string }>({});
    const [showPwdHelp, setShowPwdHelp] = useState(false);

    const navigate = useNavigate();

    const handleSubmit = async (event: FormEvent) => {
        event.preventDefault();
        setLoading(true);
        setError(null);

        const errors = validateUserRegistration({ username, email, password });
        if (errors.password) setShowPwdHelp(true);
        if (Object.keys(errors).length > 0) {
            setFieldErrors(errors);
            setLoading(false);
            return;
        }
        setFieldErrors({});

        try {
            await authService.register({ username, email, password });
            navigate('/login', { state: { message: 'Registered successfully! Please log in.' } });
        } catch (err) {
            console.error(err);
            setError(`Registration failed: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="container">
            <div className="home-container rounded-3 py-4 px-5 mt-5">
                <h1 className="text-center text-outline mb-4">Register</h1>

                {error && (
                    <div className="alert alert-danger text-center" role="alert" style={{ whiteSpace: 'pre-line' }}>
                        {error}
                    </div>
                )}

                <form onSubmit={handleSubmit}>
                    <div className="mb-4">
                        <label htmlFor="username" className="form-label">
                            Username
                        </label>
                        <input
                            type="text"
                            className="form-control"
                            id="username"
                            value={username}
                            onChange={(e) => setUsername(e.target.value)}
                            maxLength={16}
                            required
                            disabled={loading}
                        />
                        {fieldErrors.username && (
                            <div className="invalid-feedback d-block">{fieldErrors.username}</div>
                        )}
                    </div>

                    <div className="mb-4">
                        <label htmlFor="email" className="form-label">
                            Email
                        </label>
                        <input
                            type="email"
                            className="form-control"
                            id="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                            disabled={loading}
                        />
                        {fieldErrors.email && (
                            <div className="invalid-feedback d-block">{fieldErrors.email}</div>
                        )}
                    </div>

                    <div className="mb-4">
                        <label htmlFor="password" className="form-label">
                            Password
                            <button
                                type="button"
                                className="btn btn-link btn-sm p-0 ms-2 password-info-btn"
                                aria-controls="passwordHelp"
                                aria-expanded={showPwdHelp}
                                onClick={() => setShowPwdHelp(s => !s)}
                                title="Show password requirements"
                            >
                                {/* Use Bootstrap Icons for crisper rendering */}
                                <i className="bi bi-info-circle" aria-hidden="true" />
                                <span className="visually-hidden">Show password requirements</span>
                            </button>
                        </label>
                        <input
                            type="password"
                            className="form-control"
                            id="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            aria-describedby={showPwdHelp || !!fieldErrors.password ? 'passwordHelp' : undefined}
                            required
                            disabled={loading}
                        />
                        {fieldErrors.password && (
                            <div className="invalid-feedback d-block">{fieldErrors.password}</div>
                        )}
                        <PasswordHelp id="passwordHelp" visible={showPwdHelp || !!fieldErrors.password} />
                    </div>

                    <div className="d-grid gap-2">
                        <button type="submit" className="btn btn-primary btn-lg" disabled={loading}>
                            {loading ? 'Registering...' : 'Register'}
                        </button>
                    </div>
                </form>

                <div className="text-center mt-4">
                    <p className="mb-0">
                        Already have an account? <Link to="/login" className="text-decoration-none">Log in here</Link>
                    </p>
                </div>
            </div>
        </div>
    );
}
