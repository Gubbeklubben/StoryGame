import React, { useMemo } from 'react';
import { Link } from 'react-router-dom';
import type { ChoiceMinimalDto, GameStateDto } from '@/api';

interface CurrentActViewProps {
    act: GameStateDto;
    onChoiceSelected: (choice: ChoiceMinimalDto) => void;
}

const API_URL = import.meta.env.VITE_API_URL || '';

const CurrentActView: React.FC<CurrentActViewProps> = ({ act, onChoiceSelected }) => {

    const imageUrl = useMemo(() => {
        if (act.imagePath) {
            const cleanPath = act.imagePath.startsWith('/')
                ? act.imagePath.substring(1)
                : act.imagePath;

            return `${API_URL}/${cleanPath}`;
        }

        const random = Math.floor(Math.random() * 9) + 1;
        return `/img/random/${random}.webp`;
    }, [act.imagePath]);

    const handleChoiceClick = (choice: ChoiceMinimalDto) => {
        onChoiceSelected(choice);
    };

    return (
        <>
            {/* React 19 flytter disse automatisk til <head> */}
            <title>{act.title} | StoryGame</title>
            <meta name="description" content={act.description?.substring(0, 150) || ''} />
            <div className="play-mode row justify-content-center mt-4">
                <div className="col-12 col-md-10 col-lg-8">
                    <div
                        className="card story-card"
                        style={{ backgroundImage: `url('${imageUrl}')` }}
                    >
                        <div className="card-header">
                            <h4 id="story-title">{act.title}</h4>
                        </div>

                        <div className="card-body position-relative d-flex flex-column">
                            <div className="play-bottom mt-auto d-flex flex-column w-100">
                                <div className="story-desc position-relative story-desc--play mb-2">
                                    <p className="lead story-text" id="story-description">
                                        {act.description}
                                    </p>
                                </div>

                                <div className="choices row g-2 mb-2">
                                    {act.choices && act.choices.length > 0 ? (
                                        act.choices.map((choice, index) => (
                                            <div key={index} className="col-12 col-md-6">
                                                <button
                                                    type="button"
                                                    className="btn choice-btn w-100 d-flex align-items-center justify-content-between"
                                                    data-choice-index={index}
                                                    onClick={() => handleChoiceClick(choice)}
                                                >
                                                    <span className="choice-text">{choice.text}</span>
                                                    <span className="choice-key">[{index + 1}]</span>
                                                </button>
                                            </div>
                                        ))
                                    ) : (
                                        <>
                                            <div className="col-12 mb-3">
                                                <div className="text-center">
                                                    <h5 className=" mb-3 story-ending">Your adventure has ended</h5>
                                                </div>
                                            </div>
                                            <div className="col-12 col-md-6">
                                                <Link
                                                    to="/game"
                                                    className="btn choice-btn w-100 d-flex align-items-center justify-content-between"
                                                >
                                                    <span className="choice-text">New Game</span>
                                                    <span className="choice-key">[1]</span>
                                                </Link>
                                            </div>
                                            <div className="col-12 col-md-6">
                                                <Link
                                                    to="/"
                                                    className="btn choice-btn w-100 d-flex align-items-center justify-content-between"
                                                >
                                                    <span className="choice-text">Home</span>
                                                    <span className="choice-key">[2]</span>
                                                </Link>
                                            </div>
                                        </>
                                    )}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </>
    );
};

export default CurrentActView;