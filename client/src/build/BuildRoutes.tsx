import { Routes, Route, Outlet, useParams } from 'react-router-dom';
import StorySettingsEditor from './pages/StorySettingsEditor';
import StoryActEditor from './pages/StoryActEditor';
import StoryDetailsList from './components/StoryDetailsList';
import BuildIndex from './pages/BuildIndex';
import PageNotFound from '../shared/PageNotFound';

// Layout with sidebar for story editing pages
const BuildEditorLayout = () => {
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

const BuildRoutes = () => {
    return (
        <Routes>
            {/* Index route - shows list of all stories with "New Story" button */}
            <Route index element={<BuildIndex />} />
            
            {/* Edit routes with sidebar */}
            <Route path="stories/:storyId" element={<BuildEditorLayout />}>
                <Route index element={<StorySettingsEditor />} />
                <Route path="acts/:storyActId" element={<StoryActEditor />} />
            </Route>
            
            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default BuildRoutes;