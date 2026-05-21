using Microsoft.EntityFrameworkCore;
using FilmArsivApp.Models;

namespace FilmArsivApp.Data
{
    public class FilmContext : DbContext
    {
        public FilmContext(DbContextOptions<FilmContext> options) : base(options)
        {
        }

        public DbSet<Film> Filmler { get; set; } = null!;
    }
}
