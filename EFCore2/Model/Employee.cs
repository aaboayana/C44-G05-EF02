using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore2.Model;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public int Age { get; set; }
    public Department Department { get; set; }
}