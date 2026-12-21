using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VetClinic.Infrastructure;

public class VetClinicContextFactory : IDesignTimeDbContextFactory<VetClinicContext>
{
    public VetClinicContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<VetClinicContext>();
        optionsBuilder.UseSqlite("Data Source=vetclinic.db");
        return new VetClinicContext(optionsBuilder.Options);
    }
}
