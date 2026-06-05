using Microsoft.EntityFrameworkCore;
using Reservaciones.Models;

namespace Reservaciones.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Room> Room => Set<Room>();
        public DbSet<Reservation> Reservation => Set<Reservation>();

    }
}
