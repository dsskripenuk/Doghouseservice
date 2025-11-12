using Doghouseservice.Data;
using Doghouseservice.Model;
using Doghouseservice.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doghouseservice.Tests.Services
{
    public class DogServiceTests
    {
        private AppDbContext GetCleanContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            var context = new AppDbContext(options);

            context.Database.EnsureCreated();
            context.Dogs.RemoveRange(context.Dogs);
            context.SaveChanges();

            return context;
        }

        [Fact]
        public async Task AddDogAsync_ReturnsFalse_WhenDuplicate()
        {
            var context = GetCleanContext();
            var service = new DogService(context);

            await service.AddDogAsync(new Dog { Name = "Neo", Color = "red", Tail_Length = 22, Weight = 32 });
            var result = await service.AddDogAsync(new Dog { Name = "Neo", Color = "red", Tail_Length = 22, Weight = 32 });

            Assert.False(result.success);
            Assert.Contains("exists", result.message.ToLower());
        }

        [Fact]
        public async Task AddDogAsync_ReturnsTrue_WhenNewDog()
        {
            var context = GetCleanContext();
            var service = new DogService(context);

            var result = await service.AddDogAsync(new Dog { Name = "Rocky", Color = "brown", Tail_Length = 10, Weight = 15 });

            Assert.True(result.success);
            Assert.Contains("success", result.message.ToLower());
        }

        [Fact]
        public async Task GetDogsAsync_SortsByWeightDescending()
        {
            var context = GetCleanContext();
            context.Dogs.AddRange(
                new Dog { Name = "Dog1", Color = "red", Tail_Length = 10, Weight = 10 },
                new Dog { Name = "Dog2", Color = "red", Tail_Length = 12, Weight = 30 },
                new Dog { Name = "Dog3", Color = "red", Tail_Length = 14, Weight = 20 }
            );
            await context.SaveChangesAsync();

            var service = new DogService(context);
            var dogs = (await service.GetDogsAsync("weight", "desc", null, null)).ToList();

            for (int i = 1; i < dogs.Count; i++)
            {
                Assert.True(dogs[i - 1].Weight >= dogs[i].Weight);
            }
        }

        [Fact]
        public async Task GetDogsAsync_PaginatesCorrectly()
        {
            var context = GetCleanContext();
            for (int i = 0; i < 5; i++)
                context.Dogs.Add(new Dog { Name = $"Dog{i}", Color = "black", Tail_Length = 5, Weight = 5 });
            await context.SaveChangesAsync();

            var service = new DogService(context);
            var dogs = (await service.GetDogsAsync(null, null, 2, 2)).ToList();

            Assert.Equal(2, dogs.Count);
        }
    }
}
