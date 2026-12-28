namespace CV.Core.Models;

public sealed record Certification
{
    public required string Name { get; init; }
    public string? Issuer { get; init; }
    public DateOnly? IssueDate { get; init; }
    public string? CredentialUrl { get; init; }
}