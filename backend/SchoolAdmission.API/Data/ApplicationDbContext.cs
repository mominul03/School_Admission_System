using Microsoft.EntityFrameworkCore;
using SchoolAdmission.API.Models;

namespace SchoolAdmission.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<SchoolClass> SchoolClasses => Set<SchoolClass>();

    public DbSet<AdmissionHold> AdmissionHolds => Set<AdmissionHold>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdmissionHold>()
            .HasOne(hold => hold.SchoolClass)
            .WithMany()
            .HasForeignKey(hold => hold.ClassId)
            .IsRequired();
    }
}
