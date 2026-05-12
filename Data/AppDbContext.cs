using Microsoft.EntityFrameworkCore;
using PhotoStudioApi.Models;

namespace PhotoStudioApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }

        public DbSet<StudioRoom> StudioRooms { get; set; }

        public DbSet<Booking> Bookings { get; set; }
    }
}