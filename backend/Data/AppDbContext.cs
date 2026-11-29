using FoundBureau.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FoundBureau.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Statement> Statements => Set<Statement>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("locations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("app_users", table => table.HasCheckConstraint(
                "app_users_role_check", "role IN ('Applicant', 'Dispatcher', 'DutyOfficer')"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Login).HasColumnName("login").HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.Login).IsUnique().HasDatabaseName("app_users_login_uq");
            entity.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(120).IsRequired();
            entity.Property(x => x.Role).HasColumnName("role").HasMaxLength(24).IsRequired();
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash");
        });

        modelBuilder.Entity<Statement>(entity =>
        {
            entity.ToTable("statements", table =>
            {
                table.HasCheckConstraint("statements_kind_check", "kind IN ('Found', 'Lost')");
                table.HasCheckConstraint("statements_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                table.HasCheckConstraint("statements_title_length_check", "char_length(title) BETWEEN 5 AND 80");
                table.HasCheckConstraint("statements_description_length_check", "char_length(description) BETWEEN 10 AND 500");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Number).HasColumnName("number").HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.Number).IsUnique().HasDatabaseName("statements_number_uq");
            entity.Property(x => x.Kind).HasColumnName("kind").HasMaxLength(8).IsRequired();
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            entity.Property(x => x.LocationId).HasColumnName("location_id");
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(12).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone");
            entity.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");
            entity.HasIndex(x => x.Status).HasDatabaseName("statements_status_idx");
            entity.HasIndex(x => x.LocationId).HasDatabaseName("statements_location_id_idx");
            entity.HasIndex(x => x.CreatedAt).HasDatabaseName("statements_created_at_idx");
            entity.HasOne(x => x.Location).WithMany().HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.AssigneeUser).WithMany().HasForeignKey(x => x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
