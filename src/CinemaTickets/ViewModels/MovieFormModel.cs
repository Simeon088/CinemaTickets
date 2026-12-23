using System.ComponentModel.DataAnnotations;
using cinemaTickets.Data.Enums;
using cinemaTickets.Models;

namespace cinemaTickets.ViewModels;

public class MovieFormModel : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required, Range(typeof(decimal), "0.01", "99999999.99",
    ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }

    [Required, Display(Name = "Image URL")]
    public string ImageURL { get; set; } = "/images/placeholder.svg";

    [Required, DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required, DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

    [EnumDataType(typeof(MovieCategory))]
    public MovieCategory MovieCategory { get; set; } = MovieCategory.Action;

    [Range(1, int.MaxValue)]
    public int CinemaId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProducerId { get; set; }

    public List<int> ActorIds { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
            yield return new ValidationResult("End date must be after start date.", [nameof(EndDate)]);
        if (decimal.Round(Price, 2) != Price)
            yield return new ValidationResult("Price must have at most two decimal places.", [nameof(Price)]);
    }

    public Movie ToEntity() => new()
    {
        Id = Id,
        Name = Name,
        Description = Description,
        Price = Price,
        ImageURL = ImageURL,
        StartDate = StartDate,
        EndDate = EndDate,
        MovieCategory = MovieCategory,
        CinemaId = CinemaId,
        ProducerId = ProducerId,
        Actors_Movies = ActorIds.Distinct().Select(id => new Actor_Movie { ActorId = id, MovieId = Id }).ToList()
    };

    public static MovieFormModel FromEntity(Movie movie) => new()
    {
        Id = movie.Id,
        Name = movie.Name,
        Description = movie.Description,
        Price = movie.Price,
        ImageURL = movie.ImageURL,
        StartDate = movie.StartDate,
        EndDate = movie.EndDate,
        MovieCategory = movie.MovieCategory,
        CinemaId = movie.CinemaId,
        ProducerId = movie.ProducerId,
        ActorIds = movie.Actors_Movies.Select(a => a.ActorId).ToList()
    };
}
