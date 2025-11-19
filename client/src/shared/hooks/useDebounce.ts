import { useRef, useCallback, useEffect } from 'react';

/**
 * Internal helper to manage timeout cleanup
 */
function useTimeoutCleanup() {
    const timeoutsRef = useRef<Map<string | number, ReturnType<typeof setTimeout>>>(new Map());
    
    useEffect(() => {
        return () => {
            timeoutsRef.current.forEach(timeout => clearTimeout(timeout));
            timeoutsRef.current.clear();
        };
    }, []);
    
    return timeoutsRef;
}

/**
 * Custom hook for debouncing function calls with accumulation of updates.
 * 
 * @param callback - The function to debounce
 * @param delay - Delay in milliseconds (default: 500)
 * @returns A debounced function that accumulates updates
 */
export function useDebounce<T extends Record<string, any>>(
    callback: (updates: T) => Promise<void> | void,
    delay: number = 500
) {
    const timeoutsRef = useTimeoutCleanup();
    const pendingUpdatesRef = useRef<T>({} as T);
    const SINGLE_KEY = 'single';

    const debouncedFunction = useCallback((updates: Partial<T>) => {
        // Accumulate changes
        pendingUpdatesRef.current = { ...pendingUpdatesRef.current, ...updates } as T;
        
        // Clear existing timeout
        const existingTimeout = timeoutsRef.current.get(SINGLE_KEY);
        if (existingTimeout) {
            clearTimeout(existingTimeout);
        }
        
        // Set new timeout
        const newTimeout = setTimeout(async () => {
            const finalUpdates = { ...pendingUpdatesRef.current };
            pendingUpdatesRef.current = {} as T; // Clear pending updates
            timeoutsRef.current.delete(SINGLE_KEY);
            
            await callback(finalUpdates);
        }, delay);
        
        timeoutsRef.current.set(SINGLE_KEY, newTimeout);
    }, [callback, delay, SINGLE_KEY]);

    return debouncedFunction;
}

/**
 * Custom hook for debouncing multiple items by ID (useful for collections like choices).
 * 
 * @param callback - The function to debounce, receives (id, updates)
 * @param delay - Delay in milliseconds (default: 500)
 * @returns A debounced function that accumulates updates per ID
 */
export function useDebounceById<T extends Record<string, any>>(
    callback: (id: number, updates: T) => Promise<void> | void,
    delay: number = 500
) {
    const timeoutsRef = useTimeoutCleanup();
    const pendingUpdatesRef = useRef<Map<number, T>>(new Map());

    const debouncedFunction = useCallback((id: number, updates: Partial<T>) => {
        // Accumulate changes for this specific ID
        const currentPending = pendingUpdatesRef.current.get(id) || ({} as T);
        pendingUpdatesRef.current.set(id, { ...currentPending, ...updates } as T);
        
        // Clear existing timeout for this ID
        const existingTimeout = timeoutsRef.current.get(id);
        if (existingTimeout) {
            clearTimeout(existingTimeout);
        }
        
        // Set new timeout for this ID
        const newTimeout = setTimeout(async () => {
            const finalUpdates = pendingUpdatesRef.current.get(id);
            pendingUpdatesRef.current.delete(id);
            timeoutsRef.current.delete(id);
            
            if (finalUpdates) {
                await callback(id, finalUpdates);
            }
        }, delay);
        
        timeoutsRef.current.set(id, newTimeout);
    }, [callback, delay]);

    return debouncedFunction;
}