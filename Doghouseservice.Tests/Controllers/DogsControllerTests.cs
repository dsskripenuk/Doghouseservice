using Doghouseservice.Controllers;
using Doghouseservice.Model;
using Doghouseservice.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doghouseservice.Tests.Controllers
{
    public class DogsControllerTests
    {
        [Fact]
        public void Ping_ReturnsVersionString()
        {
            var controller = new DogsController(null!);
            var result = controller.Ping() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal("Dogshouseservice.Version1.0.1", result.Value);
        }

        [Fact]
        public async Task GetDogs_ReturnsOkResult()
        {
            var mockService = new Mock<IDogService>();
            mockService.Setup(s => s.GetDogsAsync(null, null, null, null))
                       .ReturnsAsync(new List<Dog> {
                           new Dog { Name = "Neo", Color = "red", Tail_Length = 22, Weight = 32 }
                       });

            var controller = new DogsController(mockService.Object);
            var result = await controller.GetDogs(null, null, null, null);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dogs = Assert.IsAssignableFrom<IEnumerable<Dog>>(okResult.Value);
            Assert.Single(dogs);
        }

        [Fact]
        public async Task CreateDog_ReturnsOk_WhenValid()
        {
            var mockService = new Mock<IDogService>();
            mockService.Setup(s => s.AddDogAsync(It.IsAny<Dog>()))
                       .ReturnsAsync((true, "Dog created successfully."));

            var controller = new DogsController(mockService.Object);
            var dog = new Dog { Name = "Doggy", Color = "black", Tail_Length = 10, Weight = 20 };
            var result = await controller.CreateDog(dog);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Dog created successfully.", okResult.Value);
        }

        [Fact]
        public async Task CreateDog_ReturnsConflict_WhenDuplicate()
        {
            var mockService = new Mock<IDogService>();
            mockService.Setup(s => s.AddDogAsync(It.IsAny<Dog>()))
                       .ReturnsAsync((false, "Dog already exists."));

            var controller = new DogsController(mockService.Object);
            var result = await controller.CreateDog(
                new Dog { Name = "Neo", Color = "red", Tail_Length = 22, Weight = 32 });

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task CreateDog_ReturnsBadRequest_WhenInvalidModel()
        {
            var mockService = new Mock<IDogService>();
            var controller = new DogsController(mockService.Object);
            controller.ModelState.AddModelError("Weight", "Required");

            var result = await controller.CreateDog(new Dog());
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
