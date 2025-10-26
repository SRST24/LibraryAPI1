using LibraryAPI1.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI1.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookLoan> BookLoans { get; set; }
}