using System.ComponentModel.DataAnnotations.Schema;

namespace Project3.Model.Entity;

[Table("user_positions")]
public class UserPosition
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int PositionId { get; set; }
    public Position Position { get; set; } = null!;
}
