using System.ComponentModel.DataAnnotations;

public class OngoingOrder
{
    [Key]
    [MaxLength(36)]
    public required string OngoingOrderGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string UserGuid { get; set; }
    public required DomainUser DomainUserNavigation { get; set; }
    [MaxLength(36)]
    public required string ProducerGuid { get; set; }
    public required Producer ProducerNavigation { get; set; }
    [MaxLength(36)]
    public required string ProductGuid { get; set; }
    public required Product ProductNavigation { get; set; }
    public required DateTime CollectionDate { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}