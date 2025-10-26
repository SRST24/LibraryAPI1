using System.ComponentModel.DataAnnotations;
using LibraryAPI1.Models;

namespace LibraryAPI1.Dto.User;

public class UserRegisterDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, MinLength(6)]
    public string Password { get; set; } = null!;

    [Required]
    public Role Role { get; set; } = Role.User;
}