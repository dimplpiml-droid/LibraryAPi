using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryTasks.Models;

public class Issuance
{
    [Key]
    public Guid Id { get; set; }
    
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }
    
    [ForeignKey(nameof(Book))]
    public Guid BookId { get; set; }
    
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public int DuratoinDays { get; set; } = 14;
    public DateTime? ReturnDate { get; set; }
    
    [AllowedValues("Активна", "Возвращена", "Просрочена", 
        ErrorMessage = "Статус должен быть 'Активна', 'Возвращена' или 'Просрочена'.")]
    public string Status { get; set; }  = string.Empty;
}