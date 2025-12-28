using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore2.Model;

public class UserProfile
{
    public int UserProfileId { get; set; }
    public string Bio { get; set; }
    
    [ForeignKey("User")]
    public int UserId { get; set; }
    public User User { get; set; }
}