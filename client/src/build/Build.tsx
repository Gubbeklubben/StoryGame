import { Routes, Route, Outlet, useParams } from 'react-router-dom';
import EditStory from './EditStory';
import EditStoryAct from './EditStoryAct';
import StoryDetailsList from './StoryDetailsList';
import BuildIndex from './BuildIndex';
import PageNotFound from '../shared/PageNotFound';

// Layout with sidebar for story editing pages
const BuildEditLayout = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);

    return (
        <div className="container-fluid mt-3">
            <div className="row">
                <aside className="col-md-3 mb-3">
                    <StoryDetailsList storyId={storyId} activeStoryActId={storyActId} />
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
            {/* Index route - shows list of all stories with "New Story" button */}
            <Route index element={<BuildIndex />} />
            
            {/* Edit routes with sidebar */}
            <Route path="stories/:storyId" element={<BuildEditLayout />}>
                <Route index element={<EditStory />} />
                <Route path="acts/:storyActId" element={<EditStoryAct />} />
            </Route>
            
            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default Build;