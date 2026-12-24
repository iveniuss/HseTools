using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Client.API.Models;

public class User: IdentityUser
{
    [MaxLength(32)]
    public string? MainGroupId { get; set; }
    public int MainSubGroup { get; set; }
    public string? DeadlinesUserId { get; set; }
    public string? DeadlinesAuthToken { get; set; }
    
    public MainGroup? MainGroup { get; set; }
    public ICollection<UserOpt> UserOpts { get; set; } = new List<UserOpt>();
    
}