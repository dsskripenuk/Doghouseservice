using Doghouseservice.Model;
using Doghouseservice.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Doghouseservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DogsController : ControllerBase
    {
        private readonly IDogService _service;

        public DogsController(IDogService service)
        {
            _service = service;
        }

        [HttpGet("ping")]
        public IActionResult Ping() => Ok("Dogshouseservice.Version1.0.1");

        [HttpGet("dogs")]
        public async Task<IActionResult> GetDogs([FromQuery] string? attribute, [FromQuery] string? order,
                                                 [FromQuery] int? pageNumber, [FromQuery] int? pageSize)
        {
            var dogs = await _service.GetDogsAsync(attribute, order, pageNumber, pageSize);
            return Ok(dogs);
        }

        [HttpPost("dog")]
        public async Task<IActionResult> CreateDog([FromBody] Dog dog)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid input data.");

            var (success, message) = await _service.AddDogAsync(dog);
            if (!success)
                return Conflict(message);

            return Ok(message);
        }
    }
}
