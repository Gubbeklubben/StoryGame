import React from 'react';
import { NavLink } from 'react-router-dom';

const ChooserCards = () => {
    return (
        <div className="row justify-content-center g-3 mt-1 mb-3">
            <div className="col-md-6">
                <NavLink
                    to="/build"
                    className={({ isActive }) => `card chooser-card chooser-card-build ${isActive ? 'active' : ''}`}
                    aria-label="Go to Build page - Create and edit stories"
                >
                    <div className="card-body d-flex flex-column justify-content-center align-items-center p-3 text-center">
                        <h2>Build</h2>
                        <p>Create and edit stories</p>
                    </div>
                </NavLink>
            </div>

            <div className="col-md-6">
                <NavLink
                    to="/game"
                    className={({ isActive }) => `card chooser-card chooser-card-play ${isActive ? 'active' : ''}`}
                    aria-label="Go to Play page - Start a story and play"
                >
                    <div className="card-body d-flex flex-column justify-content-center align-items-center p-3 text-center">
                        <h2>Play</h2>
                        <p>Start a story and play</p>
                    </div>
                </NavLink>
            </div>
        </div>
    );
}

export default React.memo(ChooserCards);