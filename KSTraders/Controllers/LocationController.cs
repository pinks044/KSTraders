using Dapper;
using KSTraders.Models.Location;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KSTraders.Controllers
{
    [Authorize]
    public class LocationController : Controller
    {
        private readonly ISqlHelper _sqlHelper;

        public LocationController(ISqlHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        [HttpGet]
        public IActionResult GetCountries()
        {
            var countries = _sqlHelper.QuerySP<CountryLookupModel>("USP_Location_GetCountries", new DynamicParameters());
            return Json(countries);
        }

        [HttpGet]
        public IActionResult GetStates(int countryId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CountryId", countryId);

            var states = _sqlHelper.QuerySP<StateLookupModel>("USP_Location_GetStatesByCountry", parameters);
            return Json(states);
        }

        [HttpGet]
        public IActionResult GetCities(int stateId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@StateId", stateId);

            var cities = _sqlHelper.QuerySP<CityLookupModel>("USP_Location_GetCitiesByState", parameters);
            return Json(cities);
        }

        [HttpGet]
        public IActionResult GetByPincode(string pincode)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Pincode", pincode);

            var location = _sqlHelper.QuerySingleOrDefault<PincodeLookupModel>("USP_Location_GetByPincode", parameters);

            if (location == null)
            {
                return NotFound();
            }

            return Json(location);
        }
    }
}
