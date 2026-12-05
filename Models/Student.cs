using System.ComponentModel.DataAnnotations;

namespace 作业7.Models;

public class Student
{
    public int Id { get; set; }

    public int? UserId { get; set; }
    public AppUser? User { get; set; }

    [Required(ErrorMessage = "请输入学生姓名"), StringLength(100)]
    [Display(Name = "姓名")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "请输入邮箱"), EmailAddress(ErrorMessage = "邮箱格式不正确"), StringLength(160)]
    [Display(Name = "邮箱")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "请输入专业"), StringLength(120)]
    [Display(Name = "专业")]
    public string Major { get; set; } = string.Empty;

    [Required(ErrorMessage = "请输入学号"), StringLength(30)]
    [Display(Name = "学号")]
    public string StudentNumber { get; set; } = string.Empty;

    [Phone(ErrorMessage = "电话格式不正确"), StringLength(30)]
    [Display(Name = "电话")]
    public string? Phone { get; set; }

    [StringLength(1000)]
    [Display(Name = "个人简介")]
    public string? Bio { get; set; }

    public string? AvatarPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}