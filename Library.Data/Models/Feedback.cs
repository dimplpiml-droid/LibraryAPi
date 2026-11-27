using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace LibraryTasks.Models;

public class Feedback
{
    [Key]
    public Guid Id { get; set; }

    public int Rating { get; set; } = 1;
    
    public string Comment { get; set; } = string.Empty;
    
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }
    [ForeignKey(nameof(Book))]
    public Guid BookId { get; set; }
    
    [JsonIgnore]
    public User? User { get; set; }
    [JsonIgnore]
    public Book? Book { get; set; }
}