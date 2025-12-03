import type { StoryMinimalDto } from '@/api';
import StoryCard from '../shared/StoryCard';

type StoryListProps = {
    stories: StoryMinimalDto[];
    mode: 'game' | 'build';
    heading?: string;
    emptyMessage?: string;
};

const StoryList = ({ 
    stories,
    mode,
    heading,
    emptyMessage
}: StoryListProps) => {
    if (!stories) {
        // Global loader handles the overlay; return null to avoid duplicates
        return null;
    }

    return (
        <div className="container">
            <div className="home-container rounded-3 story-list" id="active-content-anchor" role="list">
                <h2 className="py-4 text-center text-outline">{heading}</h2>

                <div className="row justify-content-center g-3 mt-1 mb-3">
                    {stories.length === 0 ?
                        <p>{emptyMessage}</p>
                        :
                        stories.map((story) => {
                            return (
                                <StoryCard key={story.storyId} story={story} mode={mode} />
                            );
                        })
                    }
                </div>
            </div>
        </div>
    );
}

export default StoryList;