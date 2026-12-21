using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Models;

namespace VetClinic.Infrastructure;

public class VetClinicContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<AnimalModel> Animals => Set<AnimalModel>();
    public DbSet<DogModel> Dogs => Set<DogModel>();
    public DbSet<CatModel> Cats => Set<CatModel>();
    public DbSet<MedicalCardModel> MedicalCards => Set<MedicalCardModel>();
    public DbSet<VeterinarianModel> Veterinarians => Set<VeterinarianModel>();
    public DbSet<AppointmentModel> Appointments => Set<AppointmentModel>();
    public DbSet<ServiceModel> Services => Set<ServiceModel>();

    public VetClinicContext(DbContextOptions<VetClinicContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AnimalModel>(entity =>
        {
            entity.ToTable("Animals");
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.ExternalId).IsUnique();
            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<DogModel>(entity =>
        {
            entity.ToTable("Dogs");
            entity.Property(d => d.Breed).IsRequired().HasMaxLength(100);
            entity.Property(d => d.TrainingLevel).HasMaxLength(50);
        });

        modelBuilder.Entity<CatModel>(entity =>
        {
            entity.ToTable("Cats");
            entity.Property(c => c.CoatColor).IsRequired().HasMaxLength(60);
            entity.Property(c => c.FavoriteToy).HasMaxLength(80);
        });

        modelBuilder.Entity<MedicalCardModel>(entity =>
        {
            entity.ToTable("MedicalCards");
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => m.ExternalId).IsUnique();
            entity.Property(m => m.CardNumber).IsRequired().HasMaxLength(40);
            entity.Property(m => m.BloodType).HasMaxLength(20);

            entity.HasOne(m => m.Animal)
                  .WithOne(a => a.MedicalCard)
                  .HasForeignKey<MedicalCardModel>(m => m.AnimalModelId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VeterinarianModel>(entity =>
        {
            entity.ToTable("Veterinarians");
            entity.HasKey(v => v.Id);
            entity.HasIndex(v => v.ExternalId).IsUnique();
            entity.Property(v => v.FullName).IsRequired().HasMaxLength(150);
            entity.Property(v => v.Specialization).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<ServiceModel>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.ExternalId).IsUnique();
            entity.Property(s => s.Title).IsRequired().HasMaxLength(120);
        });

        modelBuilder.Entity<AppointmentModel>(entity =>
        {
            entity.ToTable("Appointments");
            entity.HasKey(ap => ap.Id);
            entity.HasIndex(ap => ap.ExternalId).IsUnique();
            entity.Property(ap => ap.Diagnosis).IsRequired().HasMaxLength(250);

            entity.HasOne(ap => ap.Animal)
                  .WithMany(a => a.Appointments)
                  .HasForeignKey(ap => ap.AnimalModelId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ap => ap.Veterinarian)
                  .WithMany(v => v.Appointments)
                  .HasForeignKey(ap => ap.VeterinarianModelId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(ap => ap.Services)
                  .WithMany(s => s.Appointments)
                  .UsingEntity<Dictionary<string, object>>(
                      "AppointmentServices",
                      right => right.HasOne<ServiceModel>().WithMany().HasForeignKey("ServiceId"),
                      left => left.HasOne<AppointmentModel>().WithMany().HasForeignKey("AppointmentId"));
        });
    }
}
