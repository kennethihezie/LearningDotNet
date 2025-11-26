using LearningDotnet.BookFeature.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningDotnet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; } //Used to register the model
    }
}