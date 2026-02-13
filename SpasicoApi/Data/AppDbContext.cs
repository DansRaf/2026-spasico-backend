using Microsoft.EntityFrameworkCore;
using SpasicoApi.Models;

namespace SpasicoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Daftarkan entitas utama (instruksi dosen poin 6)
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mekanisme Data Seeding statis (Instruksi Dosen Poin 6)
        modelBuilder.Entity<Booking>().HasData(
            new Booking
            {
                Id = 1,
                RequesterName = "DansRaf",
                RoomName = "Lab Jaringan",
                // Ganti DateTime.Now menjadi tanggal tetap
                BookingDate = new DateTime(2026, 2, 13, 10, 0, 0),
                Status = "Approved"
            },
            new Booking
            {
                Id = 2,
                RequesterName = "Budi",
                RoomName = "Aula Utama",
                // Ganti DateTime.Now.AddDays(1) menjadi tanggal tetap
                BookingDate = new DateTime(2026, 2, 14, 14, 0, 0),
                Status = "Pending"
            }
        );
    }
}