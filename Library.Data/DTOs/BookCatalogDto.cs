namespace LibraryTasks.DTOs;

public class BookCatalogDto
{
    public string Title { get; set; } 
    public string Genre { get; set; } 
    public int Year { get; set; } 
    public string Isbn { get; set; } 
    public int Count { get; set; } = 0;
    public string Author { get; set; }
    public double Rating { get; set; }
}