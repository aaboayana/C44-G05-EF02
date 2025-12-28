using EntityFrameWork.AssignmentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore2.Configuration;

public class Stud_CourseConfiguration:IEntityTypeConfiguration<Stud_Course>
{
    public void Configure(EntityTypeBuilder<Stud_Course> SC)
    {
        SC.HasKey(sc=>new
        {
            sc.CourseId,
            sc.StudId
        });
    }
}