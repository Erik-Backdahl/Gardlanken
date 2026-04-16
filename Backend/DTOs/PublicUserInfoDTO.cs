using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class PublicUserInfoDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public int TotalReviews { get; set; }
        public OptionalUserParameters OptionalUserParameters { get; set; } = new();
    }
}
