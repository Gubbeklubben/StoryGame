import StoryDetailsList from './StoryDetailsList';

const Build = () => {
    // Test with a story ID - replace with an actual story ID from your database
    const testStoryId = 1;
    const testActiveActId = null; // or a specific act ID to test highlighting

    return (
        <div className="container mt-4">
            <div className="row">
                <div className="col-md-3">
                    <h5>Story Details (Test)</h5>
                    <StoryDetailsList 
                        storyId={testStoryId} 
                        activeStoryActId={testActiveActId} 
                    />
                </div>
                <div className="col-md-9">
                    <h2>Story Builder</h2>
                    <p>This section is under construction.</p>
                    <p className="text-muted">
                        The StoryDetailsList is shown on the left for testing.
                    </p>
                </div>
            </div>
        </div>
    );
};

export default Build;