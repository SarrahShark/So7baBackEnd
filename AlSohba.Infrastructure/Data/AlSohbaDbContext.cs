using AlSohba.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AlSohba.Infrastructure.Data
{
    public class AlSohbaDbContext : IdentityDbContext<ApplicationUser>
    {
        public AlSohbaDbContext(DbContextOptions<AlSohbaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<Donator> Donators { get; set; }

        public DbSet<VolunteerProject> VolunteerProjects { get; set; }
        public DbSet<CaseDonator> CaseDonators { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Many-to-Many: Volunteer <-> Project ----------
            modelBuilder.Entity<VolunteerProject>()
                .HasKey(vp => new { vp.VolunteerId, vp.ProjectId });

            modelBuilder.Entity<VolunteerProject>()
                .HasOne(vp => vp.Volunteer)
                .WithMany(v => v.VolunteerProjects)
                .HasForeignKey(vp => vp.VolunteerId);

            modelBuilder.Entity<VolunteerProject>()
                .HasOne(vp => vp.Project)
                .WithMany(p => p.VolunteerProjects)
                .HasForeignKey(vp => vp.ProjectId);

            // ---------- Many-to-Many: Case <-> Donator ----------
            modelBuilder.Entity<CaseDonator>()
                .HasKey(cd => new { cd.CaseId, cd.DonatorId });

            modelBuilder.Entity<CaseDonator>()
                .HasOne(cd => cd.Case)
                .WithMany(c => c.CaseDonators)
                .HasForeignKey(cd => cd.CaseId);

            modelBuilder.Entity<CaseDonator>()
                .HasOne(cd => cd.Donator)
                .WithMany(d => d.CaseDonators)
                .HasForeignKey(cd => cd.DonatorId);

            // ---------- One-to-Many: Project -> Cases ----------
            modelBuilder.Entity<Case>()
                .HasOne(c => c.Project)
                .WithMany(p => p.Cases)
                .HasForeignKey(c => c.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Unique Code ----------
            modelBuilder.Entity<Volunteer>()
                .HasIndex(v => v.Code)
                .IsUnique();

            modelBuilder.Entity<Project>()
                .HasIndex(p => p.Code)
                .IsUnique();

            modelBuilder.Entity<Case>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Donator>()
                .HasIndex(d => d.Code)
                .IsUnique();
        }
    }
}
