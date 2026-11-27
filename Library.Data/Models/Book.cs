using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace LibraryTasks.Models;

public class Book
{
    [Key]
    public Guid Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public string Genre { get; set; } =  string.Empty;
    
    public int Year { get; set; } = DateTime.UtcNow.Year;
    
    public string Isbn { get; set; } = string.Empty;
    
    [ForeignKey(nameof(Author))]
    public Guid AuthorId { get; set; }

    public int Count { get; set; } = 0;
    
    [JsonIgnore]
    public Author? Author { get; set; } 
    [JsonIgnore]
    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
