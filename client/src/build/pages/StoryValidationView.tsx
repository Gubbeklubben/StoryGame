import {Link} from "react-router-dom";
import ProblemList, {type ProblemProps} from "../components/ProblemList.tsx";
import React from "react";

interface StoryValidationViewProps {
    storyId: number;
    success: boolean;
    errors: ProblemProps[];
    warnings: ProblemProps[];
}

const StoryValidationView: React.FC<StoryValidationViewProps> = ({
    storyId,
    success,
    errors,
    warnings
}) => {
        return (
            <div className="container">
                <div
                    className="d-flex justify-content-between align-items-center mb-4">
                    <h1>Story Validation</h1>
                    <Link to={`/build/stories/${storyId}`}
                          className="btn btn-secondary">
                        <i className="bi bi-arrow-right me-2 lh-1"></i>
                        Edit Story
                    </Link>
                </div>

                {/* Overall Status */}
                <div
                    className={`alert ${success ? 'alert-success' : 'alert-warning'} mb-4`}>
                    <div className="d-flex align-items-center">
                        <i className={`bi ${success ? 'bi-check-circle' : 'bi-exclamation-circle'} me-3 fs-5 lh-1`}></i>
                        <div>

                            <p className="mb-0">
                                {`Found ${errors.length} error${errors.length !== 1 ? 's' : ''} and ${warnings.length} warning${warnings.length !== 1 ? 's' : ''}.`}
                            </p>
                        </div>
                    </div>
                </div>

                {/* Errors */}
                <ProblemList
                    title="Errors"
                    description="Problems that render a story unpublishable.
                    (Publication logic is not yet implemented)."
                    color="danger"
                    problems={errors}
                />

                {/* Warnings */}
                <ProblemList
                    title="Warnings"
                    description="Potential problems that alone are not enough to
                    block publication."
                    color="warning"
                    problems={warnings}
                />
                <div className="mt-3">
                    <Link to={`/build/stories/${storyId}`}
                          className="btn btn-secondary me-2">
                        <i className="bi bi-arrow-right me-2 lh-1"></i>
                        Edit Story
                    </Link>
                </div>
            </div>
        );
}

export default StoryValidationView;