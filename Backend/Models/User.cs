using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public Guid Guid { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime Created { get; set; }
}