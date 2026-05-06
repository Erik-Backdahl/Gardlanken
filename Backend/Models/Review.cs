using System.ComponentModel.DataAnnotations;

public class Review
{
    [Key]
    [MaxLength(36)]
    public string ReviewGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string ProducerGuid { get; set; }
    public Producer TargetNavigation { get; set; } = null!;
    [MaxLength(36)]
    public required string OriginGuid { get; set; }
    public DomainUser OriginNavigation { get; set; } = null!;
    public int Rating { get; set; }
    [MaxLength(1000)]
    public string? Content { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}
