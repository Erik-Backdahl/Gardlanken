using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    [MaxLength(36)]
    public required string DomainUserGuid { get; set; }
}