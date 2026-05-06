using System.ComponentModel.DataAnnotations;

public class OngoingOrder
{
    [Key]
    [MaxLength(36)]
    public required string OngoingOrderGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string UserGuid { get; set; }
    public DomainUser DomainUserNavigation { get; set; } = null!;
    [MaxLength(36)]
    public required string ProducerGuid { get; set; }
    public Producer ProducerNavigation { get; set; } = null!;
    [MaxLength(36)]
    public required string ProductGuid { get; set; }
    public Product ProductNavigation { get; set; } = null!;
    public required DateTime CollectionDate { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}