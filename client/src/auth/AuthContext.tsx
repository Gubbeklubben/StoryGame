import { createContext, useContext, useState, useEffect } from 'react';
import type { ReactNode } from 'react';
import { jwtDecode } from 'jwt-decode';
import type { LoginDto } from '../types/auth';
import type { User } from '../types/user';
import * as authService from './AuthService';

interface AuthContextType {
    login: (credentials: LoginDto) => Promise<void>;
    logout: () => void;
    isLoading: boolean;
    isLoggedIn: boolean;
    username: string | null;
    roles: string[];
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

interface AuthProviderProps {
    children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
    const [isLoading, setIsLoading] = useState(true);
    const [isLoggedIn, setIsLoggedIn] = useState(false);
    const [username, setUsername] = useState<string | null>(null);
    const [roles, setRoles] = useState<string[]>([]);

    useEffect(() => {
        async function load() {
            const storedToken = localStorage.getItem('token');
            if (storedToken) {
                try {
                    const decodedUser = jwtDecode<User>(storedToken);
                    if (decodedUser.exp * 1000 > Date.now()) {
                        await refreshUserInfo();
                        setIsLoggedIn(true);
                    } else {
                        localStorage.removeItem('token');
                    }
                } catch (error) {
                    localStorage.removeItem('token');
                }
            }
            setIsLoading(false);
        }

        load();
    }, []);

    const login = async (credentials: LoginDto) => {
        const newToken = await authService.login(credentials);
        localStorage.setItem('token', newToken);
        const decodedUser = jwtDecode<User>(newToken);
        console.log(decodedUser);
        await refreshUserInfo();
        setIsLoggedIn(true);
    };

    const logout = () => {
        localStorage.removeItem('token');
        setIsLoggedIn(false);
        setUsername(null);
        setRoles([]);
    };

    const refreshUserInfo = async () => {
        const userInfo = await authService.getUserInfo();
        setUsername(userInfo.username);
        setRoles(userInfo.roles);
        console.log('UserInfo:', userInfo);
    }

    return (
        <AuthContext.Provider value={{ login, logout, isLoading, isLoggedIn, username, roles }}>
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
