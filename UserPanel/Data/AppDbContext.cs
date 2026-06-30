using Microsoft.EntityFrameworkCore;
using UserPanel.Models;

namespace UserPanel.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<UserNote> UserNotes => Set<UserNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<UserNote>()
            .HasOne(n => n.AppUser)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.AppUserId);
    }
}
