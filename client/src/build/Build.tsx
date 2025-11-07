import { Routes, Route, Outlet, useParams } from 'react-router-dom';
import EditStory from './EditStory';
import StoryDetailsList from './StoryDetailsList';

// Layout for build section with sidebar. Shows StoryDetailsList when a storyId is present.
const BuildLayout = () => {
    const { storyId, storyActId } = useParams();
    const parsedStoryId = storyId ? Number(storyId) : null;
    const parsedActId = storyActId ? Number(storyActId) : null;

    return (
        <div className="container-fluid mt-3">
            <div className="row">
                <aside className="col-md-3 mb-3">
                    {parsedStoryId ? (
                        <StoryDetailsList storyId={parsedStoryId} activeStoryActId={parsedActId ?? undefined} />
                    ) : (
                        <div className="text-muted small">Select a story to begin.</div>
                    )}
                </aside>
                <div className="col-md-9">
                    <Outlet />
                </div>
            </div>
        </div>
    );
};

const Build = () => {
    return (
        <Routes>
            <Route element={<BuildLayout />}>        
                {/* Edit story settings */}
                <Route path="stories/:storyId" element={<EditStory />} />
                {/* Placeholder route for future EditStoryAct component */}
                <Route path="stories/:storyId/acts/:storyActId" element={<div>Select and edit act (WIP)</div>} />
                {/* Index route - test EditStory with story ID 1 */}
                <Route index element={
                    <div className="container">
                        <h2>Story Builder</h2>
                        <p>Test EditStory component by navigating to /build/stories/1</p>
                        <a href="/build/stories/1" className="btn btn-primary">Test Edit Story (ID: 1)</a>
                    </div>
                } />
            </Route>
        </Routes>
    );
};

export default Build;