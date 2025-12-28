using EFCore2.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore2.Configuration;

public class EmployeeConfiguration:IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> E)
    {
       // E.HasKey(e=>new
       //  {
       //      e.Id,
       //      e.Name
       //  });

        // modelBuilder.Entity<Employee>().HasKey(e => e.Id);
       E.Property(e => e.Id).UseIdentityColumn(1,1);
       E.Property(e => e.Name).IsRequired(true)
            .HasMaxLength(50)
            .HasColumnType("varchar");

       E.Ignore(e => e.Age);
    }
}