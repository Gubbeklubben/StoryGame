import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { getStaticAnalysis } from '../BuildService';
import type { StaticAnalysisResultDto, Error as ValidationError } from '@/api';
import { ErrorType } from '@/api';

const StoryValidation = () => {
    const { storyId } = useParams<{ storyId: string }>();
    const [result, setResult] = useState<StaticAnalysisResultDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchValidation = async () => {
            if (!storyId) return;
            
            setLoading(true);
            setError(null);
            try {
                const data = await getStaticAnalysis(Number(storyId));
                setResult(data);
            } catch (err) {
                console.error(err);
                setError(`Failed to validate story: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        };

        fetchValidation();
    }, [storyId]);

    const getErrorTypeDisplay = (errorType: ErrorType): string => {
        const errorTypeNames: Record<ErrorType, string> = {
            [ErrorType._0]: 'Missing Root Act',           // MissingRootAct
            [ErrorType._1]: 'Unused Act',                 // UnusedAct
            [ErrorType._2]: 'Unreachable Act',            // UnreachableAct
            [ErrorType._3]: 'Missing Goto Act Statement', // MissingGotoActStatement
            [ErrorType._4]: 'Invalid Goto Act Statement', // InvalidGotoActStatement
            [ErrorType._5]: 'Unreachable Statements'      // UnreachableStatements
        };
        return errorTypeNames[errorType] || `Error Type ${errorType}`;
    };

    const getErrorSeverity = (errorType: ErrorType): 'error' | 'warning' => {
        // Critical errors that prevent story from working
        if (errorType === ErrorType._0 || errorType === ErrorType._3 || errorType === ErrorType._4) {
            return 'error';
        }
        // Warnings for code quality issues (unused/unreachable content)
        return 'warning';
    };

    if (loading) {
        return (
            <div className="container">
                <div className="d-flex justify-content-center">
                    <div className="spinner-border" role="status">
                        <span className="visually-hidden">Validating story...</span>
                    </div>
                </div>
                <p className="text-center mt-2">Validating story...</p>
            </div>
        );
    }

    if (error) {
        return (
            <div className="container">
                <div className="alert alert-danger">
                    <h4>Validation Failed</h4>
                    <p>{error}</p>
                    <Link to={`/build/stories/${storyId}`} className="btn btn-primary">
                        Back to Story Settings
                    </Link>
                </div>
            </div>
        );
    }

    if (!result) {
        return (
            <div className="container">
                <div className="alert alert-warning">
                    No validation result available.
                </div>
            </div>
        );
    }

    const errors = result.errors.filter(err => getErrorSeverity(err.errorType) === 'error');
    const warnings = result.errors.filter(err => getErrorSeverity(err.errorType) === 'warning');

    return (
        <div className="container">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h1>Story Validation</h1>
                <Link to={`/build/stories/${storyId}`} className="btn btn-secondary">
                    Back to Story Settings
                </Link>
            </div>

            {/* Overall Status */}
            <div className={`alert ${result.ok ? 'alert-success' : 'alert-warning'} mb-4`}>
                <div className="d-flex align-items-center">
                    <i className={`bi ${result.ok ? 'bi-check-circle' : 'bi-exclamation-triangle'} me-2`}></i>
                    <div>
                        <h4 className="mb-1">
                            {result.ok ? 'Story is Valid!' : 'Story has Issues'}
                        </h4>
                        <p className="mb-0">
                            {result.ok 
                                ? 'Your story passes all validation checks and is ready to play.'
                                : `Found ${errors.length} error${errors.length !== 1 ? 's' : ''} and ${warnings.length} warning${warnings.length !== 1 ? 's' : ''}.`
                            }
                        </p>
                    </div>
                </div>
            </div>

            {/* Errors Section */}
            {errors.length > 0 && (
                <div className="mb-4">
                    <h3 className="text-danger">
                        <i className="bi bi-x-circle me-2"></i>
                        Errors ({errors.length})
                    </h3>
                    <p className="text-muted mb-3">
                        These issues prevent your story from working correctly and must be fixed.
                    </p>
                    {errors.map((error, index) => (
                        <div key={index} className="card mb-2 border-danger">
                            <div className="card-body">
                                <h5 className="card-title text-danger">
                                    {getErrorTypeDisplay(error.errorType)}
                                </h5>
                                <p className="card-text">{error.errorMessage}</p>
                                {error.actId && (
                                    <div className="text-muted small">
                                        <strong>Act ID:</strong> {error.actId}
                                        {error.choiceId && <>, <strong>Choice ID:</strong> {error.choiceId}</>}
                                        {error.stmtIndex !== null && <>, <strong>Statement:</strong> {error.stmtIndex}</>}
                                    </div>
                                )}
                            </div>
                        </div>
                    ))}
                </div>
            )}

            {/* Warnings Section */}
            {warnings.length > 0 && (
                <div className="mb-4">
                    <h3 className="text-warning">
                        <i className="bi bi-exclamation-triangle me-2"></i>
                        Warnings ({warnings.length})
                    </h3>
                    <p className="text-muted mb-3">
                        These issues may indicate unused content or potential improvements.
                    </p>
                    {warnings.map((warning, index) => (
                        <div key={index} className="card mb-2 border-warning">
                            <div className="card-body">
                                <h5 className="card-title text-warning">
                                    {getErrorTypeDisplay(warning.errorType)}
                                </h5>
                                <p className="card-text">{warning.errorMessage}</p>
                                {warning.actId && (
                                    <div className="text-muted small">
                                        <strong>Act ID:</strong> {warning.actId}
                                        {warning.choiceId && <>, <strong>Choice ID:</strong> {warning.choiceId}</>}
                                        {warning.stmtIndex !== null && <>, <strong>Statement:</strong> {warning.stmtIndex}</>}
                                    </div>
                                )}
                            </div>
                        </div>
                    ))}
                </div>
            )}

            {/* Summary and Actions */}
            <div className="mt-4 p-3 bg-light rounded">
                <h4>What's Next?</h4>
                {result.ok ? (
                    <p>Your story is ready! You can publish it for others to play.</p>
                ) : (
                    <div>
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
                        onClick={() => window.location.reload()}
                    >
                        Re-validate
                    </button>
                </div>
            </div>
        </div>
    );
};

export default StoryValidation;