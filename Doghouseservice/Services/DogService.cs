using Doghouseservice.Data;
using Doghouseservice.Model;
using Microsoft.EntityFrameworkCore;

namespace Doghouseservice.Services
{
    public class DogService : IDogService
    {
        private readonly AppDbContext _context;

        public DogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Dog>> GetDogsAsync(string? attribute, string? order, int? pageNumber, int? pageSize)
        {
            var query = _context.Dogs.AsQueryable();

            if (!string.IsNullOrEmpty(attribute))
            {
                bool desc = order?.ToLower() == "desc";
                query = attribute.ToLower() switch
                {
                    "weight" => desc ? query.OrderByDescending(d => d.Weight) : query.OrderBy(d => d.Weight),
                    "tail_length" => desc ? query.OrderByDescending(d => d.Tail_Length) : query.OrderBy(d => d.Tail_Length),
                    "name" => desc ? query.OrderByDescending(d => d.Name) : query.OrderBy(d => d.Name),
                    "color" => desc ? query.OrderByDescending(d => d.Color) : query.OrderBy(d => d.Color),
                    _ => query
                };
            }

            if (pageNumber.HasValue && pageSize.HasValue)
                query = query.Skip((pageNumber.Value - 1) * pageSize.Value).Take(pageSize.Value);

            return await query.ToListAsync();
        }

        public async Task<(bool success, string message)> AddDogAsync(Dog dog)
        {
            if (await _context.Dogs.AnyAsync(d => d.Name == dog.Name))
                return (false, "Dog with this name already exists.");

            _context.Dogs.Add(dog);
            await _context.SaveChangesAsync();
            return (true, "Dog created successfully.");
        }
    }
}
