namespace CV.Core.Models;

public sealed record PersonalInfo
{
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public string? Phone { get; init; }
    public string? Location { get; init; }
    public string? LinkedIn { get; init; }
    public string? GitHub { get; init; }
    public string? Summary { get; init; }
}