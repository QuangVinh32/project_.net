using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project3.Model.Entity;

[Table("positions")]
public class Position : BaseEntity
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<UserPosition> UserPositions { get; set; } = new List<UserPosition>();
}
