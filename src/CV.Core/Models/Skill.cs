namespace CV.Core.Models;

public sealed record Skill
{
    public required string Name { get; init; }
    public string? Category { get; init; }
}