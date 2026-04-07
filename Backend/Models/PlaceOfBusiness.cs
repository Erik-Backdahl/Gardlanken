public abstract class PlaceOfBusiness : FollowableEntity
{
    public Guid MapElementGuid { get; set; }
    public required MapElement MapElementNavigation { get; set; }

}