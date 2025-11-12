using Doghouseservice.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Doghouseservice.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Dog> Dogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dog>().HasData(
                new Dog { Name = "Neo", Color = "red & amber", Tail_Length = 22, Weight = 32 },
                new Dog { Name = "Jessy", Color = "black & white", Tail_Length = 7, Weight = 14 }
            );
        }
    }
}
