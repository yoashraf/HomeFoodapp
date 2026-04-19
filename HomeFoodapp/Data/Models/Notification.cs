using System.ComponentModel.DataAnnotations;
namespace HomeFoodapp.Data.Models;

public class Notification
{
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = null!;

    [Required]
    public string Message { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Type { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}