import { useRef, useCallback, useEffect } from 'react';

/**
 * Internal helper to manage timeout cleanup
 */
function useTimeoutCleanup() {
    const timeoutsRef = useRef<Map<number | null, ReturnType<typeof setTimeout>>>(new Map());
    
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
 * @param callback - The function to debounce, receives (updates)
 * @param delay - Delay in milliseconds (default: 500)
 * @returns A debounced function that accumulates updates
 */
export function useDebounce<T extends Record<string, any>>(
    callback: (updates: T) => Promise<void> | void,
    delay?: number
): (updates: Partial<T>) => void;

/**
 * Custom hook for debouncing multiple items by ID (useful for collections like choices).
 * 
 * @param callback - The function to debounce, receives (id, updates)
 * @param delay - Delay in milliseconds (default: 500)
 * @returns A debounced function that accumulates updates per ID
 */
export function useDebounce<T extends Record<string, any>>(
    callback: (updates: T, id: number) => Promise<void> | void,
    delay?: number
): (updates: Partial<T>, id: number) => void;

/**
 * Internal implementation for both overloads.
 * Uses a Map to track pending updates per ID (or a null key for single-item debounces).
 */
export function useDebounce<T extends Record<string, any>>(
    callback: (...args: any[]) => Promise<void> | void,
    delay: number = 500
) {
    const timeoutsRef = useTimeoutCleanup();
    const pendingUpdatesRef = useRef<Map<number | null, T>>(new Map());

    const debouncedFunction = useCallback((updates: Partial<T>, initialId?: number) => {
        // Accumulate changes for this specific ID
        const id = initialId ?? null; // Use null as the map key if no ID was passed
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
                if (initialId !== undefined) {
                    await callback(finalUpdates, initialId);
                } else {
                    await callback(finalUpdates);
                }
            }
        }, delay);
        
        timeoutsRef.current.set(id, newTimeout);
    }, [callback, delay]);

    return debouncedFunction;
}