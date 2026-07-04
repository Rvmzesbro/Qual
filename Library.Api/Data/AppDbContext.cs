using Library.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    
    public DbSet<User>  Users { get; set; }
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(p =>
        {
            p.Property(e => e.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Book>(p =>
        {
            p.Property(e => e.Status).HasConversion<string>();
            p.Property(e => e.Type).HasConversion<string>();
        });
    }
}