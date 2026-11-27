using System.ComponentModel.DataAnnotations;

namespace LibraryTasks.Models;

public class User
{
    [Key]
    public Guid Id { get; set; }
    
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    public string Role { get; set; } = "User";
    public DateTime RegistrationDate { get; set; } = DateTime.Now;
}