using Api_Intro_Task_In_Lesson.DTOs.Country;

namespace Api_Intro_Task_In_Lesson.Services.Interfaces
{
    public interface ICountryService
    {
        Task<IEnumerable<CountryDto>> GetAllAsync();
        Task CreateAsync(CountryCreateDto request);
    }
}
