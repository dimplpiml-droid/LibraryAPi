using System.ComponentModel.DataAnnotations;

namespace LibraryTasks.DTOs;

public class FeedbackDto
{
    public string Author { get; set; }
    [Range(1,5)]
    public int Rating { get; set; } 
    public string Comment { get; set; }
}