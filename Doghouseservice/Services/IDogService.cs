using Doghouseservice.Model;

namespace Doghouseservice.Services
{
    public interface IDogService
    {
        Task<IEnumerable<Dog>> GetDogsAsync(string? attribute, string? order, int? pageNumber, int? pageSize);
        Task<(bool success, string message)> AddDogAsync(Dog dog);
    }
}
