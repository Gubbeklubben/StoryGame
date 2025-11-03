import { Routes, Route } from 'react-router-dom'
import Home from './home/Home';
import Navbar from './shared/Navbar';
import StoryList from './game/StoryList';

function App() {
  return (
    <>
        { /* Skip link for keyboard users */ }
        <a href="#active-content-anchor" className="skip-link" style={{
                position: 'absolute',
                left: '-999px',
                top: 'auto',
                padding: '8px',
                background: '#fff',
                color: '#000',
                zIndex: '100'
            }}>Skip to content</a>
        <Navbar />
        <div className="container-fluid mt-2">
            <div className="row">
                { /*
                @if (IsSectionDefined("Sidebar"))
                {
                    <nav className="col-md-4 col-lg-3 sidebar">
                        @await RenderSectionAsync("Sidebar", required: false)
                    </nav>
                    <main className="col-md-8 col-lg-9 px-4">
                        @RenderBody()
                    </main>
                }
                else
                {
                    <main className="col-12 px-4">
                        @RenderBody()
                    </main>
                }
                    */}
                <Routes>
                    <Route path="/" element={<Home />} />
                    <Route path="/StoryList" element={<StoryList />} />
                    {/*<Route path="/build" element={<Build />} />*/}
                </Routes>
            </div>
        </div>

        <footer className="border-top footer text-muted">
        </footer>
        { /*@await Html.PartialAsync("_Loader") */ }
        <script src="~/lib/jquery/dist/jquery.min.js"></script>
        <script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
        <script src="~/js/site.js" asp-append-version="true"></script>
        { /*@await RenderSectionAsync("Scripts", required: false)*/ }
    </>
  )
}

export default App
