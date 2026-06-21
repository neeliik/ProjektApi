using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjektApi.Models;

namespace ProjektApi.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Projekt> Projekty => Set<Projekt>();

    public DbSet<Zadanie> Zadania => Set<Zadanie>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Projekt>()
            .HasOne(x => x.Owner)
            .WithMany(x => x.Projekty)
            .HasForeignKey(x => x.OwnerId);

        builder.Entity<Zadanie>()
            .HasOne(x => x.Projekt)
            .WithMany(x => x.Zadania)
            .HasForeignKey(x => x.ProjektId);

        builder.Entity<Zadanie>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);
    }
}