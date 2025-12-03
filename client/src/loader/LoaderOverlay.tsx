import React from 'react';
import { createPortal } from 'react-dom';
import './loader.css';

const LoaderOverlay: React.FC<{ visible: boolean }> = ({ visible }) => {
    if (typeof document === 'undefined') return null;
    if (!visible) return null;

    const overlay = (
        <div id="sg-loader-overlay" className="show" role="status" aria-live="polite" aria-busy="true">
            <div className="sg-spinner" aria-hidden="true">
                <div className="flame-core" />
            </div>
            <span className="sr-only">Loading</span>
        </div>
    );

    return createPortal(overlay, document.body);
};

export default LoaderOverlay;