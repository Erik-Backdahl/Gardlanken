using System.ComponentModel.DataAnnotations;

public class Review
{
    [Key]
    public Guid ReviewGuid { get; set; }
    public Guid ProducerGuid { get; set; }
    public required Producer TargetNavigation { get; set; }
    public Guid OriginGuid { get; set; }
    public required Customer OriginNavigation { get; set; }
    public int Rating { get; set; }
    [MaxLength(1000)]
    public string Content { get; set; } = null!;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}