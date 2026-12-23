using cinemaTickets.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CinemaTickets.Tests;

public class MoviesIntegrationTests
{
    [Fact]
    public async Task MoviesReturnsOk()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection));
            });
        });
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync();
        }
        using var response = await client.GetAsync("/Movies");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        using var missing = await client.GetAsync("/Movies/Details/999");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, missing.StatusCode);
        using var rejected = await client.PostAsync("/Actors/Create",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["FullName"] = "Example" }));
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, rejected.StatusCode);
    }
}
