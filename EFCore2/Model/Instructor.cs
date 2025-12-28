using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EFCore2.Model;

namespace EntityFrameWork.AssignmentModel;

public class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string HourRate { get; set; }
    public int Bonus { get; set; }
    public int Salary { get; set; }
    [ForeignKey("Department")]
    public int Dept_Id { get; set; }
    public Department Department { get; set; }
}