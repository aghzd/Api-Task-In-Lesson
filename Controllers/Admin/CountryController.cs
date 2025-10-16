using Api_Intro_Task_In_Lesson.DTOs.Country;
using Api_Intro_Task_In_Lesson.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Intro_Task_In_Lesson.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CountryCreateDto request)
        {
            await _countryService.CreateAsync(request);
            return Ok();
        }
    }
}
