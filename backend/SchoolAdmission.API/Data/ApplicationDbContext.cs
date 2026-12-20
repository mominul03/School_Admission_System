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
}