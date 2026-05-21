using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DemoRounting.Models;

namespace DemoRounting.Configuration
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasData(
                new Company { Id = new Guid("c9d4c053-49b6-410c-bc78-2d54a9991870"), Name = "IT_Solutions", Address = "583 Wall Street", Country = "USA" },
                new Company { Id = new Guid("3d490a70-94ce-4d15-9494-20eea0795dab"), Name = "Admin_Solutions", Address = "999 Main Street", Country = "USA" }
            );
        }
    }
}
