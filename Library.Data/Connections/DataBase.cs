using DotNetEnv;
using LibraryTasks.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryTasks.Connections;

public class DataBase : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Feedback>  Feedbacks { get; set; }
    public DbSet<Issuance> Issuances { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Env.Load();
        
        var connectionString = Env.GetString("DATABASE_CONNECTION");
        
        optionsBuilder.UseNpgsql(connectionString);
    }
}