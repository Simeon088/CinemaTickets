using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models;

public abstract class Person
{
    public int Id { get; set; }

    [Required, Display(Name = "Profile Picture")]
    public string ProfilePictureURL { get; set; } = string.Empty;

    [Required, Display(Name = "Full Name"), StringLength(50, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required, Display(Name = "Biography")]
    public string Bio { get; set; } = string.Empty;
}
