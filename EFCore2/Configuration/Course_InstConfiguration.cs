using EntityFrameWork.AssignmentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore2.Configuration;

public class Course_InstConfiguration:IEntityTypeConfiguration<Course_Inst>
{
    public void Configure(EntityTypeBuilder<Course_Inst> CI)
    {
        CI.HasKey(CI=>new
        {
            CI.CourseId,
            CI.InstId
        });
        
    }
}