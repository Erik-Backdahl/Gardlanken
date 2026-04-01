using System.ComponentModel.DataAnnotations;

public class Follow
{
    [Key]
    public Guid FollowGuid { get; set; }
    public Guid OriginGuid { get; set; }
    public FollowableEntity OriginNavigation { get; set; } = null!;
    public Guid FollowedId { get; set; }
    public FollowableEntity FollowedNavigation { get; set; } = null!;
}