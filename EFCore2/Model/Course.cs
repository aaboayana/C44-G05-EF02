using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWork.AssignmentModel;

public class Course
{
    public int Id { get; set; }
    [MaxLength(30)]
    [MinLength(10)]
    public string? Fname { get; set; }
    [Required]
    public string? duration { get; set; }
    [Column(TypeName = "varchar")]
    public string? Description { get; set; }
    [ForeignKey("Topic")]
    public int TopId { get; set; }
    public Topic Topic { get; set; }
}