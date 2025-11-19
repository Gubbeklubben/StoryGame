import { useRef, useCallback, useEffect } from 'react';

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
    const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);
    const pendingUpdatesRef = useRef<T>({} as T);

    // Cleanup timeout on unmount
    useEffect(() => {
        return () => {
            if (timeoutRef.current !== null) {
                clearTimeout(timeoutRef.current);
            }
        };
    }, []);

    const debouncedFunction = useCallback((updates: Partial<T>) => {
        // Accumulate changes
        pendingUpdatesRef.current = { ...pendingUpdatesRef.current, ...updates } as T;
        
        // Clear existing timeout
        if (timeoutRef.current !== null) {
            clearTimeout(timeoutRef.current);
        }
        
        // Set new timeout
        timeoutRef.current = setTimeout(async () => {
            const finalUpdates = { ...pendingUpdatesRef.current };
            pendingUpdatesRef.current = {} as T; // Clear pending updates
            
            await callback(finalUpdates);
        }, delay);
    }, [callback, delay]);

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
    const timeoutsRef = useRef<Map<number, ReturnType<typeof setTimeout>>>(new Map());
    const pendingUpdatesRef = useRef<Map<number, T>>(new Map());

    // Cleanup timeouts on unmount
    useEffect(() => {
        return () => {
            timeoutsRef.current.forEach(timeout => clearTimeout(timeout));
            timeoutsRef.current.clear();
            pendingUpdatesRef.current.clear();
        };
    }, []);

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