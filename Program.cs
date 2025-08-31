using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MovieCatalogAPI.Data;
using MovieCatalogAPI.Models;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure in-memory database
builder.Services.AddDbContext<MovieCatalogContext>(opt =>
    opt.UseInMemoryDatabase("MovieCatalogDb"));

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<MovieCatalogContext>();
    context.Database.EnsureCreated();
    
    if (!context.Directors.Any())
    {
        context.Directors.AddRange(
            new Director { Name = "Steven Spielberg" },
            new Director { Name = "Quentin Tarantino" }
        );
        context.SaveChanges();
    }
    
    if (!context.Movies.Any())
    {
        var spielberg = context.Directors.Single(d => d.Name == "Steven Spielberg");
        var tarantino = context.Directors.Single(d => d.Name == "Quentin Tarantino");
        
        context.Movies.AddRange(
            new Movie { Title = "Jurassic Park", ReleaseYear = 1993, DirectorId = spielberg.Id },
            new Movie { Title = "Pulp Fiction", ReleaseYear = 1994, DirectorId = tarantino.Id }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
