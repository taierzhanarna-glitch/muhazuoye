using System.ComponentModel.DataAnnotations;

namespace 作业7.Models;

public static class TestStatuses
{
    public const string Pending = "待执行";
    public const string Passed = "通过";
    public const string Failed = "失败";
}

public class TestCase
{
    public int Id { get; set; }
    [Required, StringLength(10)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
    [Required] public string Steps { get; set; } = string.Empty;
    [Required] public string ExpectedResult { get; set; } = string.Empty;
    public string Status { get; set; } = TestStatuses.Pending;
    public string? ActualResult { get; set; }
    public string? Notes { get; set; }
    public string? Evidence { get; set; }
    public string? ExecutedBy { get; set; }
    public DateTime? ExecutedAt { get; set; }
}

public class TestResultViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "请选择测试状态")]
    public string Status { get; set; } = TestStatuses.Pending;
    [Required(ErrorMessage = "请填写实际结果")]
    [Display(Name = "实际结果")]
    public string ActualResult { get; set; } = string.Empty;
    [StringLength(1000)]
    [Display(Name = "备注")]
    public string? Notes { get; set; }
    [StringLength(500)]
    [Display(Name = "证据路径")]
    public string? Evidence { get; set; }
}
