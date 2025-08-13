using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceSlot.Domain.Models;

namespace SpaceSlot.Storage.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
  public void Configure(EntityTypeBuilder<Reservation> builder)
  {
    builder.HasKey(k => k.ID);
    builder.HasOne(u => u.User)
      .WithMany(r => r.Reservations)
      .HasForeignKey(k => k.UID);
    builder.HasOne(r => r.Room)
      .WithMany(r => r.Reservations)
      .HasForeignKey(k => k.RoomID);
  }
}