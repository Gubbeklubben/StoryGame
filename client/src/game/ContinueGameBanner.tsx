import React from 'react';
import { useNavigate } from 'react-router-dom';
import type { GameStateDto } from '@/api';

interface ContinueGameBannerProps {
    gameState: GameStateDto;
    onDismiss: () => void;
}

const ContinueGameBanner: React.FC<ContinueGameBannerProps> = ({ gameState, onDismiss }) => {
    const navigate = useNavigate();

    const handleContinue = () => {
        navigate('/game/current-act');
    };

    const handleDismiss = () => {
        onDismiss();
    };

    return (
        <div className="container mb-4">
            <div 
                className="alert alert-info d-flex align-items-center justify-content-between border-0 shadow-sm" 
                role="alert"
                style={{ 
                    background: 'linear-gradient(135deg, #d1ecf1 0%, #bee5eb 100%)',
                    borderLeft: '4px solid #0dcaf0'
                }}
            >
                <div className="d-flex align-items-center">
                    <i className="bi bi-play-circle me-3 text-info" style={{ fontSize: '1.5rem' }}></i>
                    <div>
                        <h6 className="alert-heading mb-1 text-info-emphasis">Game in Progress</h6>
                        <p className="mb-0 text-info-emphasis">
                            Continue your adventure in <strong>{gameState.title}</strong>
                        </p>
                    </div>
                </div>
                <div className="d-flex gap-2 align-items-center">
                    <button 
                        type="button" 
                        className="btn btn-info btn-sm fw-semibold"
                        onClick={handleContinue}
                        aria-label={`Continue playing ${gameState.title}`}
                    >
                        <i className="bi bi-play-fill me-1"></i>
                        Continue
                    </button>
                    <button 
                        type="button" 
                        className="btn-close opacity-75" 
                        onClick={handleDismiss}
                        aria-label="Dismiss continue game banner"
                    ></button>
                </div>
            </div>
        </div>
    );
};

export default ContinueGameBanner;