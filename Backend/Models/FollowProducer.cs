using System.ComponentModel.DataAnnotations;

public class FollowProducer
{
    [Key]
    public Guid FollowGuid { get; set; }
    public Guid OriginGuid { get; set; }
    public User OriginNavigation { get; set; } = null!;
    public Guid FollowedId { get; set; }
    public User FollowedNavigation { get; set; } = null!;
}
