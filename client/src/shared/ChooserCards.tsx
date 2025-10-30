import React from 'react';

const ChooserCards = () => {
    return (
        // Reusable chooser cards (layout-agnostic)
        <div className="row justify-content-center g-3 mt-1 mb-3">
            <div className="col-md-6">
                <a asp-controller="Build" asp-action="Index" className="card chooser-card chooser-card-build" aria-label="Go to Build page - Create and edit stories">
                    <div className="card-body d-flex flex-column justify-content-center align-items-center p-3">
                        <h2>Build</h2>
                        <p>Create and edit stories</p>
                    </div>
                </a>
            </div>

            <div className="col-md-6">
                <a asp-controller="Game" asp-action="StoryList" className="card chooser-card chooser-card-play" aria-label="Go to Play page - Start a story and play">
                    <div className="card-body d-flex flex-column justify-content-center align-items-center p-3">
                        <h2>Play</h2>
                        <p>Start a story and play</p>
                    </div>
                </a>
            </div>
        </div>
    );
}

export default ChooserCards;