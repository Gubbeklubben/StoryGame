import { Link } from "react-router-dom";
import IssueList, { type Issue } from "../components/IssueList";

interface StoryValidationViewProps {
    storyId: number;
    success: boolean;
    errors: Issue[];
    warnings: Issue[];
    fetchData: () => void;
}

const StoryValidationView: React.FC<StoryValidationViewProps> = ({
    storyId,
    success,
    errors,
    warnings,
    fetchData
}) => {
        return (
        <div className="container">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h1>Story Validation</h1>
                <Link to={`/build/stories/${storyId}`} className="btn btn-secondary">
                    Back to Story Settings
                </Link>
            </div>

            {/* Overall Status */}
            <div className={`alert ${success ? 'alert-success' : 'alert-warning'} mb-4`}>
                <div className="d-flex align-items-center">
                    <i className={`bi ${success ? 'bi-check-circle' : 'bi-exclamation-triangle'} me-3 fs-1 lh-1`}></i>
                    <div>
                        <h4 className="mb-1">
                            {success ? 'Story is Valid!' : 'Story has Issues'}
                        </h4>
                        <p className="mb-0">
                            {success 
                                ? 'Your story passes all validation checks and is ready to play.'
                                : `Found ${errors.length} error${errors.length !== 1 ? 's' : ''} and ${warnings.length} warning${warnings.length !== 1 ? 's' : ''}.`
                            }
                        </p>
                    </div>
                </div>
            </div>

            {/* Errors */}
            <IssueList
                title="Errors"
                description="These issues prevent your story from working correctly and must be fixed."
                color="danger"
                issues={errors}
            />

            {/* Warnings */}
            <IssueList
                title="Warnings"
                description="These issues may indicate unused content or potential improvements."
                color="warning"
                issues={warnings}
            />

            {/* Summary and Actions */}
            <div className="mt-4 p-3 bg-light rounded text-dark">
                <h4 className="text-dark">What's Next?</h4>
                {success ? (
                    <p className="text-dark">Your story is ready! You can publish it for others to play.</p>
                ) : (
                    <div className="text-dark">
                        <p>To fix these issues:</p>
                        <ul>
                            <li><strong>Missing Root Act:</strong> Set a starting act in Story Settings</li>
                            <li><strong>Missing Goto Statements:</strong> Add navigation choices to acts that lead somewhere</li>
                            <li><strong>Invalid Goto Statements:</strong> Check that referenced acts exist</li>
                            <li><strong>Unused Acts:</strong> Connect acts to your story flow or remove them</li>
                            <li><strong>Unreachable Acts:</strong> Make sure all acts can be reached from the root act</li>
                            <li><strong>Unreachable Statements:</strong> Remove dead code or fix conditional logic</li>
                        </ul>
                    </div>
                )}
                <div className="mt-3">
                    <Link to={`/build/stories/${storyId}`} className="btn btn-primary me-2">
                        Edit Story
                    </Link>
                    <button 
                        type="button" 
                        className="btn btn-outline-secondary"
                        onClick={fetchData}
                    >
                        Re-validate
                    </button>
                </div>
            </div>
        </div>
    );
}

export default StoryValidationView;