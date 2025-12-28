using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EFCore2.Model;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EntityFrameWork.AssignmentModel;

public class Student
{
    public int Id { get; set; }
    public string Fname { get; set; }
    public string LName  { get; set; }
    public string Address { get; set; }
    public int Age { get; set; }
    [ForeignKey("Department")]
    public int DepId { get; set; }
    public Department Department { get; set; }
}