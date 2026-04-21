using System.ComponentModel.DataAnnotations;

public class OptionalUserParameters
{
    [MaxLength(300)]
    public string[]? ContactEmail { get; set; }
    [MaxLength(100)]
    public string[]? PhoneNumber { get; set; }
    [MaxLength(500)]
    public string[]? Address { get; set; }
    
}