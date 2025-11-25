import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { getStaticAnalysis } from '../BuildService';
import type { Problem, StaticAnalysisResultDto } from '@/api';
import StoryValidationView from './StoryValidationView';
import { ErrorBanner } from '@/shared/AlertBanner';
import type { ProblemProps } from '../components/ProblemList';

const StoryValidation = () => {
    const storyId = Number(useParams().storyId);
    const [result, setResult] = useState<StaticAnalysisResultDto | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const fetchData = async () => {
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
    };

    useEffect(() => {
        fetchData();
    }, [storyId]);

    const mapProblemToProblemProps = (problems: Problem[]): ProblemProps[] => {
        return problems.map(({actId, title, description}) => ({
            url: actId ? `/build/stories/${storyId}/acts/${actId}` : undefined,
            title,
            description,
        }));
    }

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
            errors={mapProblemToProblemProps(result.errors)}
            warnings={mapProblemToProblemProps(result.warnings)}
        />
    )
};

export default StoryValidation;