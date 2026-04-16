using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Backend.DTOs
{
    public class CreateOrUpdateUserDTO
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string PrivateEmailAddress { get; set; } = null!;
        public bool IsUser { get; set; } = true;
        public OptionalUserParameters OptionalUserParameters { get; set; } = new();
    }
}
