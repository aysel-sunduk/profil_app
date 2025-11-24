using System.ComponentModel.DataAnnotations;

namespace UserProfileApp.Models;

public class UserProfile
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = default!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;

    [Required]
    [StringLength(256)]
    public string PasswordHash { get; set; } = default!;

    public string? ProfileImagePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

