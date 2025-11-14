
import StoryList from '../shared/StoryList';
import * as SharedService from '../shared/SharedService';
import type { StoryMinimalDto } from '@/api';
import { useEffect, useState } from 'react';

export const GameIndex = () => {
    const [stories, setStories] = useState<StoryMinimalDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const load = async () => {
            try {
                const data = await SharedService.fetchStories();
                setStories(data);
            } catch (err) {
                console.error(err);
                setError(`Failed to get list of stories: ${err instanceof Error ? err.message : err}`);
            } finally {
                setLoading(false);
            }
        };
        load();
    }, []);

    if (loading) {
        return <div className="container"><p className="text-muted">Loading stories…</p></div>;
    }

    if (error) {
        return <div className="container"><div className="alert alert-danger">{error}</div></div>;
    }

    return <StoryList
        stories={stories}
        mode="game"
        heading="Available Stories"
        emptyMessage="No stories available."
    />;
}

export default GameIndex;