import { createContext, useContext, useState, useEffect } from 'react';
import type { ReactNode } from 'react';
import { jwtDecode } from 'jwt-decode';
import type { LoginDto } from '../types/auth';
import type { User } from '../types/user';
import * as authService from './AuthService';

interface AuthContextType {
    user: User | null;
    token: string | null;
    login: (credentials: LoginDto) => Promise<void>;
    logout: () => void;
    isLoading: boolean;
    isAdmin: boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

interface AuthProviderProps {
    children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
    const [user, setUser] = useState<User | null>(null);
    const [token, setToken] = useState<string | null>(localStorage.getItem('token'));
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
        const storedToken = localStorage.getItem('token');
        if (storedToken) {
            try {
                const decodedUser = jwtDecode<User>(storedToken);
                if (decodedUser.exp * 1000 > Date.now()) {
                    setUser(decodedUser);
                    setToken(storedToken);
                } else {
                    localStorage.removeItem('token');
                }
            } catch (error) {
                localStorage.removeItem('token');
            }
        }
        setIsLoading(false);
    }, []);

    const login = async (credentials: LoginDto) => {
        const response = await authService.login(credentials);
        const { token: newToken } = response;
        localStorage.setItem('token', newToken);
        const decodedUser = jwtDecode<User>(newToken);
        setUser(decodedUser);
        setToken(newToken);
    };

    const logout = () => {
        localStorage.removeItem('token');
        setUser(null);
        setToken(null);
    };

    const isAdmin = user?.role === 'Admin' || (Array.isArray(user?.role) && user.role.includes('Admin'));

    return (
        <AuthContext.Provider value={{ user, token, login, logout, isLoading, isAdmin }}>
            {!isLoading && children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const context = useContext(AuthContext);
    if (context === undefined) {
        throw new Error('useAuth must be used within an AuthProvider');
    }
    return context;
}
