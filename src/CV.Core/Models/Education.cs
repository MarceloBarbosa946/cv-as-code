namespace CV.Core.Models;

public sealed record Education
{
    public required string Institution { get; init; }
    public required string Degree { get; init; }
    public required DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
}