using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    [MaxLength(36)]
    public string? DomainUserGuid { get; set; }

    public DomainUser? DomainUser { get; set; }
}