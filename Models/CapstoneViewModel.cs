namespace 作业7.Models;

public sealed class CapstoneViewModel
{
    public int StudentCount { get; set; }
    public int UserCount { get; set; }
    public int AdminCount { get; set; }
    public IReadOnlyList<Student> RecentStudents { get; set; } = [];
    public IReadOnlyList<ChecklistItem> Checklist { get; init; } = [];
    public IReadOnlyList<TestScenario> Tests { get; init; } = [];
    public IReadOnlyList<FixedIssue> FixedIssues { get; init; } = [];
}

public sealed record ChecklistItem(string Title, string Description, string Status, string Icon);

public sealed record TestScenario(string Id, string Scenario, string ExpectedResult, string Status);

public sealed record FixedIssue(string Title, string Cause, string Solution);
