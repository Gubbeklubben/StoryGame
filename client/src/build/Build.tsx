import { Routes, Route, Outlet, useParams, Link } from 'react-router-dom';
import EditStory from './EditStory';
import EditStoryAct from './EditStoryAct';
import StoryDetailsList from './StoryDetailsList';
import PageNotFound from '../shared/PageNotFound';

// Layout for build section with sidebar. Shows StoryDetailsList when a storyId is present.
const BuildLayout = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);

    return (
        <div className="container-fluid mt-3">
            <div className="row">
                {storyId ? <>
                    <aside className="col-md-3 mb-3">
                        <StoryDetailsList storyId={storyId} activeStoryActId={storyActId} />
                    </aside>
                    <div className="col-md-9">
                        <Outlet />
                    </div>
                </> : (
                    <Outlet />
                )}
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
                <Route path="stories/:storyId/acts/:storyActId" element={<EditStoryAct />} />
                {/* Index route - test EditStory with story ID 1 */}
                <Route index element={
                    <div className="container">
                        <h2>Story Builder</h2>
                        <p>TODO: implement this page</p>
                        <p>Test EditStory component by navigating to /build/stories/1</p>
                        <Link to="/build/stories/1" className="btn btn-primary">Test Edit Story (ID: 1)</Link>
                    </div>
                } />
                <Route path="*" element={<PageNotFound />} />
            </Route>
        </Routes>
    );
};

export default Build;