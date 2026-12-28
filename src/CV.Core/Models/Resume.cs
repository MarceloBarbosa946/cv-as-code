namespace CV.Core.Models;

public sealed record Resume
{
    public required PersonalInfo PersonalInfo { get; init; }

    public List<WorkExperience> Experiences { get; init; } = [];
    public List<Education> Education { get; init; } = [];
    public List<Skill> Skills { get; init; } = [];
    public List<Certification> Certifications { get; init; } = [];
}