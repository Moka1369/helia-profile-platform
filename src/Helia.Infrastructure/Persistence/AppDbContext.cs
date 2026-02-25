using System.Reflection;
using Helia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Helia.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!; //EF Core erkennt das automatisch als Datenbanktabelle
    public DbSet<UserProfile> UserProfiles { get; set; } = null!;
    public DbSet<Picture> Pictures { get; set; } = null!;
    
    public DbSet<UserStat> UserStats { get; set; } = null!;
    public DbSet<UserInterest> UserInterests { get; set; } = null!;
    public DbSet<UserStoryItem> UserStoryItems { get; set; } = null!;
public DbSet<UserQuote> UserQuotes { get; set; } = null!;
    

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // modelBuilder.Entity<Customer>().HasKey(c => c.Id);

        // Registriert automatisch alle Konfigurationen aus dem Assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

//Bei Clean Architecture ist es Best Practice,
//  die Konfiguration der Datenbankentitäten nicht direkt im DbContext,
//  sondern in separaten Klassen mit IEntityTypeConfiguration<T> unterzubringen.
