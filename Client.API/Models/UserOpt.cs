using System.ComponentModel.DataAnnotations;

namespace Client.API.Models;

public class UserOpt
{
    public required string UserId { get; set; }
    [MaxLength(32)]
    public required string OptGroupId { get; set; }
    public int Subgroup { get; set; }
    
    public OptGroup? OptGroup { get; set; }
    public User? User { get; set; }
}