using Doghouseservice.Data;
using Doghouseservice.Middleware;
using Doghouseservice.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("DogsDb"));
builder.Services.AddScoped<IDogService, DogService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRateLimiting(10);

app.MapControllers();
app.Run();