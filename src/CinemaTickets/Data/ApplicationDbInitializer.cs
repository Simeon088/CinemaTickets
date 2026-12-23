using cinemaTickets.Data.Enums;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data;

public static class ApplicationDbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Cinemas.AnyAsync(cancellationToken) ||
            await db.Actors.AnyAsync(cancellationToken) ||
            await db.Producers.AnyAsync(cancellationToken) ||
            await db.Movies.AnyAsync(cancellationToken))
        {
            return;
        }

        const string image = "/images/placeholder.svg";
        var cinemas = Enumerable.Range(1, 5).Select(i => new Cinema
        {
            Name = $"Cinema {i}",
            Description = $"Description of cinema {i}",
            Logo = image
        }).ToList();
        var actors = Enumerable.Range(1, 5).Select(i => new Actor
        {
            FullName = $"Actor {i}",
            Bio = $"Biography of actor {i}",
            ProfilePictureURL = image
        }).ToList();
        var producers = Enumerable.Range(1, 5).Select(i => new Producer
        {
            FullName = $"Producer {i}",
            Bio = $"Biography of producer {i}",
            ProfilePictureURL = image
        }).ToList();
        var movies = new List<Movie>()
                    {
                        new Movie()
                        {
                            Name = "Life",
                            Description = "This is the Life movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(-10),
                            EndDate = DateTime.Now.AddDays(10),
                            Cinema = cinemas[2],
                            Producer = producers[2],
                            MovieCategory = MovieCategory.Documentary
                        },
                        new Movie()
                        {
                            Name = "The Shawshank Redemption",
                            Description = "This is the Shawshank Redemption description",
                            Price = 29.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now,
                            EndDate = DateTime.Now.AddDays(3),
                            Cinema = cinemas[0],
                            Producer = producers[0],
                            MovieCategory = MovieCategory.Action
                        },
                        new Movie()
                        {
                            Name = "Ghost",
                            Description = "This is the Ghost movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now,
                            EndDate = DateTime.Now.AddDays(7),
                            Cinema = cinemas[3],
                            Producer = producers[3],
                            MovieCategory = MovieCategory.Horror
                        },
                        new Movie()
                        {
                            Name = "Race",
                            Description = "This is the Race movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(-10),
                            EndDate = DateTime.Now.AddDays(-5),
                            Cinema = cinemas[0],
                            Producer = producers[1],
                            MovieCategory = MovieCategory.Documentary
                        },
                        new Movie()
                        {
                            Name = "Scoob",
                            Description = "This is the Scoob movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(-10),
                            EndDate = DateTime.Now.AddDays(-2),
                            Cinema = cinemas[0],
                            Producer = producers[2],
                            MovieCategory = MovieCategory.Cartoon
                        },
                        new Movie()
                        {
                            Name = "Cold Soles",
                            Description = "This is the Cold Soles movie description",
                            Price = 39.50m,
                            ImageURL = "/images/placeholder.svg",
                            StartDate = DateTime.Now.AddDays(3),
                            EndDate = DateTime.Now.AddDays(20),
                            Cinema = cinemas[0],
                            Producer = producers[4],
                            MovieCategory = MovieCategory.Drama
                        }
        };
        var links = new (int Actor, int Movie)[]
        {
            (0, 0), (2, 0), (0, 1), (3, 1), (0, 2), (1, 2), (4, 2), (1, 3), (2, 3), (3, 3), (1, 4), (2, 4), (3, 4), (4, 4), (2, 5), (3, 5), (4, 5)
        };
        db.AddRange(cinemas);
        db.AddRange(actors);
        db.AddRange(producers);
        db.AddRange(movies);
        foreach (var (actor, movie) in links)
        {
            db.Actors_Movies.Add(new Actor_Movie { Actor = actors[actor], Movie = movies[movie] });
        }
        await db.SaveChangesAsync(cancellationToken);
    }
}
