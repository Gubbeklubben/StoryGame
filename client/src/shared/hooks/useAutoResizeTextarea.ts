import { useLayoutEffect, useRef } from 'react';

// Small hook that returns a ref for a textarea which will auto-resize
// to fit its content whenever the value changes or the user types.
export function useAutoResizeTextarea(value?: string) {
    const ref = useRef<HTMLTextAreaElement | null>(null);

    useLayoutEffect(() => {
        const el = ref.current;
        if (!el) return;

        const resize = () => {
            el.style.height = 'auto';
            el.style.height = `${el.scrollHeight}px`;
        };

        el.addEventListener('input', resize);
        return () => el.removeEventListener('input', resize);
    }, []);

    useLayoutEffect(() => {
        const el = ref.current;
        if (!el) return;

        el.style.height = 'auto';
        el.style.height = `${el.scrollHeight}px`;
    }, [value]);

    return ref;
}

export default useAutoResizeTextarea;
