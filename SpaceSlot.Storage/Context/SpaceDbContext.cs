using Microsoft.EntityFrameworkCore;
using SpaceSlot.Domain.Models;
using SpaceSlot.Storage.Configurations;
namespace SpaceSlot.Storage.Context;

public class SpaceDbContext(DbContextOptions<SpaceDbContext> options) : DbContext(options)
{
  public DbSet<User> Users { get; set; }
  public DbSet<Role> Roles { get; set; }
  public DbSet<Room> Rooms { get; set; }
  public DbSet<RoomType> RoomTypes { get; set; }
  public DbSet<Reservation> Reservations { get; set; }
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfiguration(new UserConfiguration());
    modelBuilder.ApplyConfiguration(new ReservationConfiguration());
    modelBuilder.ApplyConfiguration(new RoomConfiguration());
    modelBuilder.ApplyConfiguration(new RoleConfiguration());
    modelBuilder.ApplyConfiguration(new RoomTypeConfiguration());
    base.OnModelCreating(modelBuilder);
  }
}