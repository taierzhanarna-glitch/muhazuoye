using System.ComponentModel.DataAnnotations;

namespace 作业7.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = Roles.Student;

    public string? AvatarPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Student? StudentProfile { get; set; }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Student = "Student";
}