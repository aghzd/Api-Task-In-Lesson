using Api_Intro_Task_In_Lesson.Data;
using Api_Intro_Task_In_Lesson.DTOs.Country;
using Api_Intro_Task_In_Lesson.Models;
using Api_Intro_Task_In_Lesson.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api_Intro_Task_In_Lesson.Services
{
    public class CountryService : ICountryService
    {
        private readonly AppDbContext _context;
        public CountryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CountryCreateDto request)
        {
            Country country = new() 
            {
                Name = request.Name,
                Population = request.Population
            };
            await _context.AddAsync(country);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CountryDto>> GetAllAsync()
        {
            var countries = await _context.Countries.Include(c => c.Cities).Select(c => new CountryDto
            {
                Id = c.Id,
                Name = c.Name,
                Population = c.Population
            }).ToListAsync();
            return countries;
        }

    }
}
