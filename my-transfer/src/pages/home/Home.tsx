import {useEffect, useState} from "react";
import {GetAll} from "../../components/Axios/CountryService.ts";
import "./Home.css";

interface Country {
    id: number;
    name: string;
    code: string;
    slug: string;
    image: string;
}

const Home = () =>{

    const [countries, setCountries] = useState<Country[]>([])

    useEffect(() => {
        const getAllCountries = async () => {
            const data = await GetAll();
            setCountries(data);
        };
        getAllCountries();
    }, []);

    return(
        <>
            <div className = "container">

                <h2 className = "text-center mt-5">Доставимо з комфортом до таких країн</h2>


                <div className = "d-flex flex-row gap-3 flex-wrap align-items-center mt-5">
                    {
                        countries.map(item => (
                            <div className = "country-card">
                                <img src = {`http://localhost:5242/images/${item.image}`} alt = {item.name} key = {item.name} width={450} height={300} />

                                <div className = "country-overlay">
                                    <h2>{item.name}</h2>
                                    <a>Дізнатися більше</a>
                                </div>
                            </div>
                        ))
                    }
                </div>

            </div>
        </>
    );
}

export default Home;