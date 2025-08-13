using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceSlot.Domain.Models;

namespace SpaceSlot.Storage.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
  public void Configure(EntityTypeBuilder<Room> builder)
  {
    builder.HasKey(k => k.ID);
    builder.HasMany(r => r.Reservations)
      .WithOne(r => r.Room)
      .HasForeignKey(k => k.RoomID);
    builder.HasOne(t => t.Type)
      .WithMany(r => r.Rooms)
      .HasForeignKey(k => k.TypeID);
    builder.HasMany(u => u.Users)
      .WithOne(r => r.Room)
      .HasForeignKey(k => k.RoomID);
  }
}