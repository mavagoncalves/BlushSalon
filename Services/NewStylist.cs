using System.ComponentModel.DataAnnotations;

namespace BlushSalon.Services;

public class NewStylist
{
    [Required, StringLength(60), Display(Name = "First name")]
    public string FirstName { get; set; } = "";
    [Required, StringLength(60), Display(Name = "Last name")]
    public string LastName { get; set; } = "";
    [Required, StringLength(80)]
    public string Specialization { get; set; } = "";
    [StringLength(240)]
    public string? Bio { get; set; }
}
