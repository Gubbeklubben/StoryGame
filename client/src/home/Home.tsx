import ChooserCards from "../shared/ChooserCards";

const Home = () => {
    return <>
        <ChooserCards />
        <div className="container text-center py-5 home-welcome text-outline">
            <h1 className="text-outline">Welcome to StoryGame</h1>
            <p className="lead">Choose <em>Build</em> to create new stories, or <em>Play</em> to start an adventure.</p>
        </div>
    </>;
}

export default Home;