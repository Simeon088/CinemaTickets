using System.ComponentModel.DataAnnotations;
using cinemaTickets.Models;

namespace cinemaTickets.ViewModels;

public class ProducerFormModel
{
    public int Id { get; set; }

    [Required, StringLength(50, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string ProfilePictureURL { get; set; } = string.Empty;

    [Required]
    public string Bio { get; set; } = string.Empty;

    public Producer ToEntity() => new() { Id = Id, FullName = FullName, ProfilePictureURL = ProfilePictureURL, Bio = Bio };

    public static ProducerFormModel FromEntity(Producer entity) => new() { Id = entity.Id, FullName = entity.FullName, ProfilePictureURL = entity.ProfilePictureURL, Bio = entity.Bio };
}
