using System.ComponentModel.DataAnnotations;
using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CinemaTickets.Tests;

public class MoviesServiceTests
{
    [Fact]
    public async Task SeedIsIdempotentAndFilterFindsPartialMatches()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        await ApplicationDbInitializer.SeedAsync(db);
        await ApplicationDbInitializer.SeedAsync(db);
        Assert.Equal(6, await db.Movies.CountAsync());
        var service = new MoviesService(db, NullLogger<MoviesService>.Instance);
        var match = Assert.Single(await service.FilterAsync("Shawshank"));
        var details = await service.GetByIdAsync(match.Id);
        Assert.NotNull(details);
        Assert.NotNull(details.Cinema);
        Assert.NotNull(details.Producer);
        Assert.NotEmpty(details.Actors_Movies);
        Assert.All(details.Actors_Movies, link => Assert.NotNull(link.Actor));
        Assert.Null(await service.GetByIdAsync(-1));
        await service.DeleteAsync(-1);
    }

    [Fact]
    public void MovieFormRejectsBadDatesAndPrice()
    {
        var model = new MovieFormModel
        {
            Name = "Example",
            Description = "Example description",
            CinemaId = 1,
            ProducerId = 1,
            Price = 0,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today
        };
        var results = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), results, true));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(model.Price)));
        model.Price = 10m;
        results.Clear();
        Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), results, true));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(model.EndDate)));
    }

    [Fact]
    public void SqlServerModelMatchesMigrationSnapshot()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=ModelOnly;Integrated Security=true;TrustServerCertificate=true").Options);
        Assert.False(db.Database.HasPendingModelChanges());
    }
}
