using System.ComponentModel.DataAnnotations;

namespace 作业7.Models;

public class BugRecord
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
    [Required] public string Symptom { get; set; } = string.Empty;
    [Required] public string Cause { get; set; } = string.Empty;
    [Required] public string Evidence { get; set; } = string.Empty;
    [Required] public string Solution { get; set; } = string.Empty;
    public DateTime FixedAt { get; set; } = DateTime.UtcNow;
}
