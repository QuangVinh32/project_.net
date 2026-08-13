using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace Project3.Model.Entity;

[Table("users")]
[Index(nameof(Email), IsUnique = true)]
public class User : BaseEntity
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // B3
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public ICollection<UserPosition> UserPositions { get; set; } = new List<UserPosition>();
}

