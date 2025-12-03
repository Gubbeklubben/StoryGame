export const apiFetchConfig = {
    onUnauthorized: undefined as ((message?: string) => void) | undefined
};

export type ApiFetchOptions = {
    showLoader?: boolean; // default: true
    loaderDelay?: number; // ms to wait before showing loader, default 150
};

export class ApiError extends Error {
    public status: number;

    constructor(message: string, status: number) {
        super(message || `HTTP status ${status}`);
        this.status = status;
        this.name = 'ApiError';
    }
}

/**
 * Lightweight fetch wrapper that integrates with the global loader.
 * - Shows the loader after a short debounce to avoid flicker.
 * - Hides the loader on completion or error.
 * - Returns parsed JSON when content-type is JSON, otherwise text.
 */
export async function apiFetch<T = any>(input: RequestInfo, init?: RequestInit, opts?: ApiFetchOptions): Promise<T> {
    // Clone argument object and set defaults if not specified
    opts = {
        showLoader: opts?.showLoader ?? true,
        loaderDelay: opts?.loaderDelay ?? 150,
    };

    const w = typeof window !== 'undefined' ? (window as any) : undefined;
    const winShow = w?.showLoader ?? (() => { });
    const winHide = w?.hideLoader ?? (() => { });

    let timer, res;
    try {
        if (opts.showLoader) {
            timer = window.setTimeout(() => {
                try { winShow(); } catch (e) { }
            }, opts.loaderDelay);
        }


        const token = localStorage.getItem('token');
        if (token) {
            init ??= {};
            init.headers = {
                ...init.headers,
                'Authorization': `Bearer ${token}`
            }
        }

        res = await fetch(input, init);
    }
    finally {
        if (opts.showLoader) {
            clearTimeout(timer);
            try { winHide(); } catch (e) { }
        }
    }

    // Check if Content-Type contains application/json, application/problem+json or other json types
    const contentType = res.headers.get('Content-Type');
    const isJson = contentType && /application\/([a-z0-9.+-]+\+)?json/i.test(contentType);
    const body = isJson ?
        await res.json() :
        await res.text();

    if (!res.ok) {
        console.error('Fetch failed:');
        console.error('Request options:', init);
        console.error('Response body:', body);
        
        let message;
        if (isJson) {
            message = body.title;
            if (body.detail)
                message += '\n' + body.detail;
            if (body.errors)
                message += '\n' + Object.entries(body.errors as Record<string, string[]>)
                    .flatMap(
                        ([key, lines]) => lines.map(
                            line => `${key}: ${line}`
                        )).join('\n');

        } else {
            message = body;
        }

        if (res.status === 401)
            apiFetchConfig.onUnauthorized?.(message);
        throw new ApiError(message, res.status)
    }

    return body;
}

export default apiFetch;
