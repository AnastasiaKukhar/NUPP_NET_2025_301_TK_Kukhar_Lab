using HotelBookingSystem.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure;

public class HotelBookingSystemContext : DbContext
{
    public DbSet<RoomModel> Rooms { get; set; }
    public DbSet<StandardRoomModel> StandardRooms { get; set; }
    public DbSet<LuxuryRoomModel> LuxuryRooms { get; set; }
    public DbSet<GuestModel> Guests { get; set; }
    public DbSet<BookingOrderModel> BookingOrders { get; set; }

    public HotelBookingSystemContext()
    {
    }

    public HotelBookingSystemContext(DbContextOptions<HotelBookingSystemContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=hotel_booking_db;Username=postgres;Password=postgres"
            );
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomModel>()
            .ToTable("Rooms");

        modelBuilder.Entity<StandardRoomModel>()
            .ToTable("StandardRooms");

        modelBuilder.Entity<LuxuryRoomModel>()
            .ToTable("LuxuryRooms");

        modelBuilder.Entity<GuestModel>()
            .ToTable("Guests");

        modelBuilder.Entity<BookingOrderModel>()
            .ToTable("BookingOrders");

        modelBuilder.Entity<GuestModel>()
            .HasMany(g => g.BookingOrders)
            .WithOne(b => b.Guest)
            .HasForeignKey(b => b.GuestId);

        modelBuilder.Entity<RoomModel>()
            .HasOne(r => r.BookingOrder)
            .WithOne(b => b.Room)
            .HasForeignKey<BookingOrderModel>(b => b.RoomId);
    }
}