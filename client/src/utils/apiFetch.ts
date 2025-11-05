/**
 * Lightweight fetch wrapper that integrates with the global loader.
 * - Shows the loader after a short debounce to avoid flicker.
 * - Hides the loader on completion or error.
 * - Returns parsed JSON when content-type is JSON, otherwise text.
 */
export type ApiFetchOptions = RequestInit & {
    showLoader?: boolean; // default: true
    loaderDelay?: number; // ms to wait before showing loader, default 150
};

export async function apiFetch<T = any>(input: RequestInfo, init?: RequestInit, opts?: { showLoader?: boolean; loaderDelay?: number }): Promise<T> {
    const finalOpts: Required<Pick<ApiFetchOptions, 'showLoader' | 'loaderDelay'>> = {
        showLoader: opts?.showLoader ?? true,
        loaderDelay: opts?.loaderDelay ?? 150,
    };

    const w = typeof window !== 'undefined' ? (window as any) : undefined;
    const winShow = w?.showLoader ?? (() => { });
    const winHide = w?.hideLoader ?? (() => { });

    let timer: number | undefined;
    if (finalOpts.showLoader) {
        timer = window.setTimeout(() => {
            try {
                winShow();
            } catch (e) {
                // swallow
            }
        }, finalOpts.loaderDelay);
    }

    try {
        const res = await fetch(input, init);
        if (timer !== undefined) {
            clearTimeout(timer);
            timer = undefined;
        }
        if (finalOpts.showLoader) {
            try { winHide(); } catch (e) { }
        }

        if (!res.ok) {
            const body = await res.text().catch(() => '');
            throw new Error(`Request failed ${res.status} ${res.statusText} ${body}`.trim());
        }

        const contentType = res.headers.get('content-type') || '';
        if (contentType.includes('application/json')) {
            return res.json();
        }

        return (await res.text()) as unknown as T;
    } catch (err) {
        if (timer !== undefined) {
            clearTimeout(timer);
            timer = undefined;
        }
        if (finalOpts.showLoader) {
            try { winHide(); } catch (e) { }
        }
        throw err;
    }
}

export default apiFetch;
