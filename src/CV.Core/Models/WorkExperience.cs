namespace CV.Core.Models;

public sealed record WorkExperience
{
    public required string Company { get; init; }
    public required string Position { get; init; }
    public required DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool IsCurrent { get; init; }
    public List<string> Responsibilities { get; init; } = [];
}