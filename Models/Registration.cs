using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models;

public class Registration
{
    public int Id { get; set; }
    public int EventId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    public DateTime RegistrationDate { get; set; } = DateTime.Now;

    public string? PhoneNumber { get; set; }
}
