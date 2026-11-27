namespace LibraryTasks.DTOs;

public class CreateBookDto
{
    public string Title { get; set; }=  string.Empty;
    public string Author { get; set; }=  string.Empty;
    public string Genre { get; set; } =  string.Empty;
    public int Year { get; set; } 
    public string Isbn { get; set; } = string.Empty;
    public int Count { get; set; }
}