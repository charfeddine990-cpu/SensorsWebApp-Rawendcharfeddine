using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace SensorsWebApp_Rawendcharfeddine.Models
{
   public class SensorsDbContext : DbContext
    {
        public SensorsDbContext(DbContextOptions<SensorsDbContext> options)
        : base(options)
        {
        }
        public DbSet<Station> Stations { get; set; }
        public DbSet<capteur> Capteurs { get; set; }
    }
}
