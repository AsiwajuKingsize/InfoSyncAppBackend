using InfoSyncAppBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InfoSyncAppBackend.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<MemberContactUpdate> MemberContactUpdates { get; set; }

    public DbSet<MemberContactAnalytics> MemberContactAnalytics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MemberContactUpdate>().HasKey(x => x.Id);
        modelBuilder.Entity<MemberContactAnalytics>().HasKey(x => x.Id);
        base.OnModelCreating(modelBuilder);
    }
}