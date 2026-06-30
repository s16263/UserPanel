using System.ComponentModel.DataAnnotations;

namespace UserPanel.Models;

public class UserNote
{
    public int Id { get; set; }

    public int AppUserId { get; set; }

    public AppUser? AppUser { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
