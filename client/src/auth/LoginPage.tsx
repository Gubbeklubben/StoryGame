import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';
import { useNavigate, Link, useLocation } from 'react-router-dom';
import { useAuth } from './AuthContext';
import PasswordHelp from './PasswordHelp';
import { validateUserLogin } from './userValidator';

export default function LoginPage() {
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [fieldErrors, setFieldErrors] = useState<{ username?: string; password?: string }>({});
    const [showPwdHelp, setShowPwdHelp] = useState(false);

    const { login } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const successMessage = location.state?.message;
    const errorMessage = location.state?.error;
    useEffect(() => setError(errorMessage), []);

    const handleSubmit = async (event: FormEvent) => {
        event.preventDefault();
        setLoading(true);
        setError(null);
        setFieldErrors({});

        const errors = validateUserLogin({ username, password });
        if (errors.password) setShowPwdHelp(true);

        if (Object.keys(errors).length > 0) {
            setFieldErrors(errors);
            setLoading(false);
            return;
        }

        try {
            await login({ username, password });
            navigate('/');
        } catch (err) {
            console.error(err);
            setError(`Login failed: ${err instanceof Error ? err.message : err}`);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="container">
            <div className="home-container rounded-3 py-4 px-5 mt-5">
                <h1 className="text-center text-outline mb-4">Log In</h1>

                {successMessage && (
                    <div className="alert alert-success text-center" role="alert">
                        {successMessage}
                    </div>
                )}

                {error && (
                    <div className="alert alert-danger text-center" role="alert">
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
                            required
                            disabled={loading}
                        />
                        {fieldErrors.username && (
                            <div className="invalid-feedback d-block">{fieldErrors.username}</div>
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
                            {loading ? 'Logging in...' : 'Log In'}
                        </button>
                    </div>
                </form>

                <div className="text-center mt-4">
                    <p className="mb-0">
                        Don't have an account? <Link to="/register" className="text-decoration-none">Register here</Link>
                    </p>
                </div>
            </div>
        </div>
    );
}
