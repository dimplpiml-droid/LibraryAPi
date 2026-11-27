using System.ComponentModel.DataAnnotations;

namespace LibraryTasks.Models;

public class CreateFeedback
{
    public string BookIsbn { get; set; } = string.Empty;

    [Range(1, 5)] public int Rating { get; set; } = 5;
    
    [StringLength(1000)] 
    public string Comment { get; set; } = string.Empty;
}