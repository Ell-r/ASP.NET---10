using Core.Interfaces;
using Core.Models.Location;
using Microsoft.AspNetCore.Mvc;

namespace WebApiTransfer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController(ICountryService countryService) : ControllerBase
    {
        [HttpGet]

        public async Task<IActionResult> GetCountries()
        {
            var list = await countryService.GetListAsync();
            return Ok(list); //Код 200
        }

        [HttpPost("CreateCountry")]

        public async Task<IActionResult> CreateCountry([FromForm] CountryCreateModel model)
        {
            var item = await countryService.CreateAsync(model);
            return Ok(item);
        }
    }
}
