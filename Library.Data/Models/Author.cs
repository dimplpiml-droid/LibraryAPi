using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryTasks.Models;

public class Author
{
    [Key]
    public Guid Id { get; set; }
    
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public int BirthYear { get; set; } = DateTime.Now.Year;
    
    [JsonIgnore]
    public ICollection<Book> Books { get; set; } = new List<Book>();
}