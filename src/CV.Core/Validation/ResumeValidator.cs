using CV.Core.Models;
using System.Net.Mail;

namespace CV.Core.Validation;

public sealed class ResumeValidator
{
    private readonly TimeProvider _timeProvider;
    public ResumeValidator(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }
    public IReadOnlyList<string> Validate(Resume resume)
    {
        ArgumentNullException.ThrowIfNull(resume);

        var errors = new List<string>();
        ValidateSkills(resume.Skills, errors);
        ValidateEducation(resume.Education, errors);
        ValidateCertifications(resume.Certifications, errors, DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime));
        ValidatePersonalInfo(resume.PersonalInfo, errors);
        ValidateExperiences(resume.Experiences, errors, DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime));

        return errors;
    }

    private static void ValidateSkills(List<Skill> skills, List<string> errors)
    {
        foreach (var skill in skills)
        {
            if (string.IsNullOrWhiteSpace(skill.Name))
            {
                errors.Add("Skill name is required.");
            }
        }
    }
    private static void ValidateEducation(
        List<Education> education,
        List<string> errors)
    {
        foreach (var item in education)
        {
            if (string.IsNullOrWhiteSpace(item.Institution))
            {
                errors.Add("Institution name is required.");
            }

            if (string.IsNullOrWhiteSpace(item.Degree))
            {
                errors.Add("Degree is required.");
            }

            if (item.EndDate.HasValue &&
                item.EndDate.Value < item.StartDate)
            {
                errors.Add(
                    $"Invalid education date range for {item.Institution}.");
            }
        }
    }
    private static void ValidateCertifications(
    List<Certification> certifications,
    List<string> errors, DateOnly today)
    {
        foreach (var certification in certifications)
        {
            if (string.IsNullOrWhiteSpace(certification.Name))
            {
                errors.Add("Certification name is required.");
            }

            if (certification.IssueDate.HasValue &&
                certification.IssueDate.Value > today)
            {
                errors.Add(
                    $"Issue date for {certification.Name} cannot be in the future.");
            }
        }
    }


    private static void ValidatePersonalInfo(PersonalInfo personalInfo, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(personalInfo.FullName))
        {
            errors.Add("Full name is required.");
        }
        if (string.IsNullOrWhiteSpace(personalInfo.Email))
        {
            errors.Add("Email is required.");
        }
        else if (!IsValidEmail(personalInfo.Email))
        {
            errors.Add("E-mail format is invalid.");
        }
    }
    private static void ValidateExperiences(List<WorkExperience> experiences, List<string> errors, DateOnly today)
    {
        foreach (var experience in experiences)
        {
            if (string.IsNullOrWhiteSpace(experience.Company))
            {
                errors.Add("Company name is required.");
            }
            if (string.IsNullOrWhiteSpace(experience.Position))
            {
                errors.Add("Job position is required.");
            }
            if (experience.EndDate < experience.StartDate)
                errors.Add($"Invalid date range for {experience.Company}.");
            if (experience.StartDate > today)
            {
                errors.Add($"Start date for {experience.Company} cannot be in the future.");
            }

            if (experience.IsCurrent && experience.EndDate.HasValue)
                errors.Add($"Current experience at {experience.Company} cannot have an end date.");
        }
    }


    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);

            if (address.Address != email)
                return false;

            var domain = email.Split('@').Last();

            return domain.Contains('.') &&
                   !domain.StartsWith('.') &&
                   !domain.EndsWith('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}