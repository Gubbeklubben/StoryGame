import { useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useLoader } from './LoaderContext';

export default function RouteChangeHandler(): null {
    const location = useLocation();
    const { hideLoader } = useLoader();

    useEffect(() => {
        // Hide any legacy or global loader when the SPA route changes.
        // This ensures link clicks that call window.showLoader() won't leave the
        // overlay visible after client-side navigation.
        hideLoader();
    }, [location, hideLoader]);

    return null;
}
