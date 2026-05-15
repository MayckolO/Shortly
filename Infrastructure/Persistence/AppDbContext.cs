using Microsoft.EntityFrameworkCore;
using Shortly.Domain.Entities;

namespace Shortly.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // Nothing here
    }

    public DbSet<User> Users { get; set; } = null!;

    public DbSet<Link> Links { get; set; } = null!; 
}