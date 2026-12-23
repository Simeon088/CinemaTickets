using System.ComponentModel.DataAnnotations;
using cinemaTickets.Models;

namespace cinemaTickets.ViewModels;

public class CinemaFormModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Logo { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public Cinema ToEntity() => new() { Id = Id, Name = Name, Logo = Logo, Description = Description };

    public static CinemaFormModel FromEntity(Cinema entity) => new() { Id = entity.Id, Name = entity.Name, Logo = entity.Logo, Description = entity.Description };
}
