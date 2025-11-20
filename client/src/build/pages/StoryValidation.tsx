import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { getStaticAnalysis, getAllActs, getAct } from '../BuildService';
import type { StaticAnalysisResultDto, Error as ValidationError, ActMinimalDto, ActFullDto } from '@/api';
import { ErrorType } from '@/api';

const StoryValidation = () => {
    const { storyId } = useParams<{ storyId: string }>();
    const [result, setResult] = useState<StaticAnalysisResultDto | null>(null);
    const [actsData, setActsData] = useState<Map<number, ActFullDto>>(new Map());
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchData = async () => {
            if (!storyId) return;
            
            setLoading(true);
            setError(null);
            try {
                const numericStoryId = Number(storyId);
                
                // First get validation results and list of acts
                const [validationData, actsMinimal] = await Promise.all([
                    getStaticAnalysis(numericStoryId),
                    getAllActs(numericStoryId)
                ]);
                
                setResult(validationData);
                
                // Then fetch full details for each act (including choices)
                const actsFullPromises = actsMinimal.map(act => 
                    getAct(numericStoryId, act.actId)
                );
                const actsFull = await Promise.all(actsFullPromises);
                
                // Create a map for quick lookup
                const actsMap = new Map<number, ActFullDto>();
                actsFull.forEach(act => actsMap.set(act.actId, act));
                setActsData(actsMap);
                
            } catch (err) {
                console.error(err);
                setError(`Failed to validate story: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        };

        fetchData();
    }, [storyId]);

    const getActName = (actId: number): string => {
        const act = actsData.get(actId);
        return act ? act.title : `Act ${actId}`;
    };

    const getChoiceName = (actId: number, choiceId: number): string => {
        const act = actsData.get(actId);
        if (!act) return `Choice ${choiceId}`;
        
        const choice = act.choices.find(c => c.choiceId === choiceId);
        return choice ? `"${choice.text}"` : `Choice ${choiceId}`;
    };

    const getStatementDescription = (actId: number, choiceId: number, stmtIndex: number): string => {
        const act = actsData.get(actId);
        if (!act) return `statement ${stmtIndex}`;
        
        const choice = act.choices.find(c => c.choiceId === choiceId);
        if (!choice || !choice.statements[stmtIndex]) return `statement ${stmtIndex}`;
        
        // For now, just return the index since statements don't have display names
        return `statement ${stmtIndex + 1}`;
    };

    const formatErrorMessage = (error: ValidationError): { title: string; description: string; context: string } => {
        const actName = error.actId ? getActName(error.actId) : '';
        const choiceName = error.actId && error.choiceId ? getChoiceName(error.actId, error.choiceId) : '';
        const stmtDesc = error.actId && error.choiceId && error.stmtIndex !== null && error.stmtIndex !== undefined
            ? getStatementDescription(error.actId, error.choiceId, error.stmtIndex) 
            : '';

        let context = '';
        if (actName) {
            context = `In act "${actName}"`;
            if (choiceName) {
                context += `, choice ${choiceName}`;
                if (stmtDesc) {
                    context += `, ${stmtDesc}`;
                }
            }
        }

        return {
            title: getErrorTypeDisplay(error.errorType),
            description: error.errorMessage,
            context: context
        };
    };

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
                    {errors.map((error, index) => {
                        const formatted = formatErrorMessage(error);
                        return (
                            <div key={index} className="card mb-2 border-danger">
                                <div className="card-body">
                                    <h5 className="card-title text-danger">
                                        {formatted.title}
                                    </h5>
                                    <p className="card-text">{formatted.description}</p>
                                    {formatted.context && (
                                        <div className="text-muted small mb-2">
                                            <strong>Location:</strong> {formatted.context}
                                        </div>
                                    )}
                                    {error.actId && (
                                        <Link 
                                            to={`/build/stories/${storyId}/acts/${error.actId}`}
                                            className="btn btn-sm btn-danger"
                                        >
                                            <i className="bi bi-arrow-right me-1"></i>
                                            Go to Act
                                        </Link>
                                    )}
                                </div>
                            </div>
                        );
                    })}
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
                    {warnings.map((warning, index) => {
                        const formatted = formatErrorMessage(warning);
                        return (
                            <div key={index} className="card mb-2 border-warning">
                                <div className="card-body">
                                    <h5 className="card-title text-warning">
                                        {formatted.title}
                                    </h5>
                                    <p className="card-text">{formatted.description}</p>
                                    {formatted.context && (
                                        <div className="text-muted small mb-2">
                                            <strong>Location:</strong> {formatted.context}
                                        </div>
                                    )}
                                    {warning.actId && (
                                        <Link 
                                            to={`/build/stories/${storyId}/acts/${warning.actId}`}
                                            className="btn btn-sm"
                                            style={{
                                                backgroundColor: '#ffc107',
                                                borderColor: '#ffc107',
                                                color: '#000'
                                            }}
                                            onMouseEnter={(e) => {
                                                e.currentTarget.style.backgroundColor = '#e0a800';
                                                e.currentTarget.style.borderColor = '#d39e00';
                                            }}
                                            onMouseLeave={(e) => {
                                                e.currentTarget.style.backgroundColor = '#ffc107';
                                                e.currentTarget.style.borderColor = '#ffc107';
                                            }}
                                        >
                                            <i className="bi bi-arrow-right me-1"></i>
                                            Go to Act
                                        </Link>
                                    )}
                                </div>
                            </div>
                        );
                    })}
                </div>
            )}

            {/* Summary and Actions */}
            <div className="mt-4 p-3 bg-light rounded text-dark">
                <h4 className="text-dark">What's Next?</h4>
                {result.ok ? (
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