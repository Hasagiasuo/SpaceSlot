using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpaceSlot.Domain.Models;

namespace SpaceSlot.Storage.Configurations;

public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
{
  public void Configure(EntityTypeBuilder<RoomType> builder)
  {
    builder.HasKey(k => k.ID);
    builder.HasMany(r => r.Rooms)
      .WithOne(t => t.Type)
      .HasForeignKey(k => k.TypeID);
  }
}