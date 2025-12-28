using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameWork.AssignmentModel;

namespace EFCore2.Model;

public class Department
{
    public int Id { get; set; }
    public string DeptName { get; set; }
    public DateOnly HiringDate   { get; set; }
    public int Ins_Id { get; set; }

    [ForeignKey("Manager")]
    public int ManagerId { get; set; }
    public Employee Manager { get; set; }
    public Student Student { get; set; }
    public Instructor Instructor { get; set; }
}