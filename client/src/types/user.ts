export interface User {
    sub: string;
    email: string;
    role: string | string[];
    exp: number;
}
