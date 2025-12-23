import {Link} from "react-router-dom"
import "./Header.css";

const Header = () =>{
    return(
        <div className="d-flex flex-row header align-items-center gap-3">
            <h2><Link to = "/">Країни</Link></h2>
            <p className={"mt-3"}><Link to = "/create">Створити</Link></p>
        </div>
    );
}

export default Header;