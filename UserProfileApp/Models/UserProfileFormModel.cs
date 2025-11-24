using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace UserProfileApp.Models;

public class UserProfileFormModel
{
    public int? Id { get; set; }

    [Required]
    [Display(Name = "Ad Soyad")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    [DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string? Password { get; set; }

    [Display(Name = "Profil Resmi")]
    public IFormFile? ProfileImage { get; set; }

    public string? ExistingProfileImagePath { get; set; }
}

