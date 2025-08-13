using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceSlot.Domain.Models;
namespace SpaceSlot.Storage.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.HasKey(x => x.ID);
    builder.HasMany(r => r.Reservations)
      .WithOne(u => u.User)
      .HasForeignKey(k => k.UID);
    builder.HasOne(r => r.Room)
      .WithMany(u => u.Users)
      .HasForeignKey(k => k.RoomID);
  }
}