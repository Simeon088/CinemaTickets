using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CinemaTickets.Tests;

public class ProducerRegressionTests
{
    [Fact]
    public async Task DeleteProducerLeavesActorWithSameId()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Actors.Add(new Actor { Id = 42, FullName = "Actor", Bio = "Bio", ProfilePictureURL = "/image.png" });
        db.Producers.Add(new Producer { Id = 42, FullName = "Producer", Bio = "Bio", ProfilePictureURL = "/image.png" });
        await db.SaveChangesAsync();

        await new ProducersService(db, NullLogger<ProducersService>.Instance).DeleteAsync(42);

        Assert.True(await db.Actors.AnyAsync(a => a.Id == 42));
        Assert.False(await db.Producers.AnyAsync(p => p.Id == 42));
    }
}
