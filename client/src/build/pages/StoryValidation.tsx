import {useCallback, useEffect, useState} from 'react';
import { useParams } from 'react-router-dom';
import { getStaticAnalysis } from '../BuildService';
import type { StaticAnalysisResultDto } from '@/api';
import StoryValidationView from './StoryValidationView';
import { ErrorBanner } from '@/shared/AlertBanner';

const StoryValidation = () => {
    const storyId = Number(useParams().storyId);
    const [result, setResult] = useState<StaticAnalysisResultDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const fetchData = useCallback(async () => {
        if (!storyId) return;

        setLoading(true);
        setError(null);

        try {
            const resultDto = await getStaticAnalysis(storyId);
            setResult(resultDto);

        } catch (err) {
            console.error(err);
            setError(`Failed to validate story: ${err instanceof Error ? err.message : err}`);

        } finally {
            setLoading(false);
        }
    }, [storyId]);

    useEffect(() => {
        fetchData().then();
    }, [fetchData]);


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

    return (
        <StoryValidationView
            storyId={storyId}
            success={result.errors.length == 0}
            errors={result.errors.map(e => (
                {
                    url: e.actId ? `/build/stories/${storyId}/acts/${e.actId}` : undefined,
                    title: e.title,
                    description: e.description
                }
            ))}
            warnings={result.warnings.map(w => (
                {
                    url: w.actId ? `/build/stories/${storyId}/acts/${w.actId}` : undefined,
                    title: w.title,
                    description: w.description
                }
            ))}
        />
    )
};

export default StoryValidation;