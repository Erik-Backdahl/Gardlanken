using System.ComponentModel.DataAnnotations;

public class Review
{
    [Key]
    [MaxLength(36)]
    public string ReviewGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string ProducerGuid { get; set; }
    public required Producer TargetNavigation { get; set; }
    [MaxLength(36)]
    public required string OriginGuid { get; set; }
    public required DomainUser OriginNavigation { get; set; }
    public int Rating { get; set; }
    [MaxLength(1000)]
    public string? Content { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}
