import './App.css'
import Home from "./pages/home/Home.tsx";
import CreateCountry from "./pages/createCountry/CreateCountry.tsx";
import { Routes, Route } from "react-router-dom";
import Header from "./pages/header/Header.tsx";

function App() {

    return (
        <>
            <Header />
            <Routes>
                <Route path="/" element={<Home />} />
                <Route path="/create" element={<CreateCountry />} />
            </Routes>
        </>
    )
}

export default App
