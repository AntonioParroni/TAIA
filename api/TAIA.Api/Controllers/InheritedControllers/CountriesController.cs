using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : BaseController
    {
        private readonly IBaseRepository<CountryEntity> _countriesRepository;
        private readonly string CountryEntityName = "Country";

        public CountriesController (IBaseRepository<CountryEntity> countriesRepository)
        {
            _countriesRepository = countriesRepository;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CountryEntity>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCountries()
        {
            IEnumerable<CountryEntity> countries = await _countriesRepository.GetAllAsync();
            if (countries.Any())
            {
              LogGet(CountryEntityName);
                return new JsonResult(countries);
            }
            LogErrorOnGetNoData(CountryEntityName);
            return NotFound("no data available");
        }
    }
}