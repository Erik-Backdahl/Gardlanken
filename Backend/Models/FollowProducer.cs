using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

public class FollowProducer
{
    [Key]
    [MaxLength(36)]
    public required string FollowGuid { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(36)]
    public required string OriginGuid { get; set; }
    public required DomainUser OriginNavigation { get; set; }
    [MaxLength(36)]
    public required string FollowedId { get; set; }
    public required DomainUser FollowedNavigation { get; set; }
}
