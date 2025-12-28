using System.Reflection;
using EFCore2.Configuration;
using EFCore2.Model;
using EntityFrameWork.AssignmentModel;
using Microsoft.EntityFrameworkCore;

namespace EFCore2.Context;

public class CompanyDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    
       => optionsBuilder.UseSqlServer("Server=localhost;Database=Company2Project;User Id=SA;Password=Mohamed.faisal8114;TrustServerCertificate=True;");
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
   
       => modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    
    public DbSet<Student> Students { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Stud_Course> StudCourses { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Course_Inst> CourseInsts { get; set; }
    public DbSet<Course> Courses { get; set; }
}
