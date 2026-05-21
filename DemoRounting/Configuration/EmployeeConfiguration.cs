using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DemoRounting.Models;

namespace DemoRounting.Configuration
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasData(
                new Employee { Id = new Guid("80abbca8-664d-4b20-b5de-024705497d4a"), Name = "Sam Raiden", Age = 26, Position = "Software developer", CompanyId = new Guid("c9d4c053-49b6-410c-bc78-2d54a9991870") },
                new Employee { Id = new Guid("86dbbfd3-45f7-4d44-b47f-3ce6101e4b9a"), Name = "Kane Miller", Age = 35, Position = "Senior editor", CompanyId = new Guid("3d490a70-94ce-4d15-9494-20eea0795dab") },
                new Employee { Id = new Guid("3f2504e0-4f89-41d3-9a0c-0305e8f7d04e"), Name = "Alexandre Smith", Age = 21, Position = "Junior Software developer", CompanyId = new Guid("c9d4c053-49b6-410c-bc78-2d54a9991870") }
            );
        }
    }
}
