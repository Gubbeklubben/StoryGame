import React, { createContext, useContext, useMemo, useState, useEffect } from 'react';
import LoaderOverlay from './LoaderOverlay';

type LoaderApi = {
    showLoader: () => void;
    hideLoader: () => void;
    isVisible: boolean;
};

const LoaderContext = createContext<LoaderApi>({
    showLoader: () => { },
    hideLoader: () => { },
    isVisible: false,
});

export const useLoader = () => useContext(LoaderContext);

export const LoaderProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [visible, setVisible] = useState(false);

    const api = useMemo<LoaderApi>(() => ({
        showLoader: () => setVisible(true),
        hideLoader: () => setVisible(false),
        isVisible: visible,
    }), [visible]);

    // Expose to window for legacy scripts
    useEffect(() => {
        // Attach in a safe way and restore previous values on unmount
        const w = window as any;
        const prevShow = w.showLoader;
        const prevHide = w.hideLoader;

        w.showLoader = api.showLoader;
        w.hideLoader = api.hideLoader;

        return () => {
            if (prevShow !== undefined) w.showLoader = prevShow;
            else delete w.showLoader;
            if (prevHide !== undefined) w.hideLoader = prevHide;
            else delete w.hideLoader;
        };
    }, [api]);

    return (
        <LoaderContext.Provider value={api}>
            {children}
            <LoaderOverlay visible={visible} />
        </LoaderContext.Provider>
    );
};