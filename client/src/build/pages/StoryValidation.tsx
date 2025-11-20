import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { getStaticAnalysis, getAllActs, getAct } from '../BuildService';
import type { StaticAnalysisResultDto, Error as ValidationError, ActFullDto } from '@/api';
import type { ErrorType } from '@/api';
import StoryValidationView from './StoryValidationView';
import { ErrorBanner } from '@/shared/AlertBanner';

const StoryValidation = () => {
    const storyId = Number(useParams().storyId);
    const [result, setResult] = useState<StaticAnalysisResultDto | null>(null);
    const [actsData, setActsData] = useState<Map<number, ActFullDto>>(new Map());
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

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

    useEffect(() => {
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
        return errorType.replace(/([a-z])([A-Z])/g, '$1 $2');
    };

    const getErrorSeverity = (errorType: ErrorType): 'error' | 'warning' => {
        switch (errorType) {
            case 'MissingRootAct':
            case 'MissingGotoActStatement':
            case 'InvalidGotoActStatement':
                return 'error';
                
            case 'UnusedAct':
            case 'UnreachableAct':
            case 'UnreachableStatements':
                return 'warning';
        }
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

    if (error)
        return <ErrorBanner message={error} />;

    if (!result)
        return <ErrorBanner message="No validation result available." />;

    const issues = result.errors.map(err => ({
        type: getErrorSeverity(err.errorType),
        url: err.actId ? `/build/stories/${storyId}/acts/${err.actId}` : undefined,
        ...formatErrorMessage(err),
    }))

    const errors = issues.filter(issue => issue.type === 'error');
    const warnings = issues.filter(issue => issue.type === 'warning');

    return (
        <StoryValidationView
            storyId={storyId}
            success={result.ok}
            errors={errors}
            warnings={warnings}
            fetchData={fetchData}
        />
    )
};

export default StoryValidation;