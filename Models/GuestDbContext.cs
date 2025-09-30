using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HotelWebApi.Models;

public partial class GuestDbContext : DbContext
{
    public GuestDbContext()
    {
    }

    public GuestDbContext(DbContextOptions<GuestDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Guest> Guests { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guest>(entity =>
        {
            entity.Property(e => e.GuestId).HasColumnName("Guest_ID");
            entity.Property(e => e.BookingId).HasColumnName("Booking_ID");
            entity.Property(e => e.CheckInDate)
                .HasColumnType("datetime")
                .HasColumnName("Check_In_Date");
            entity.Property(e => e.CheckOutDate)
                .HasColumnType("datetime")
                .HasColumnName("Check_Out_Date");
            entity.Property(e => e.GuestName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Guest_Name");
            entity.Property(e => e.PricePerNight).HasColumnName("Price_Per_Night");
            entity.Property(e => e.RoomNo).HasColumnName("Room_No");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
