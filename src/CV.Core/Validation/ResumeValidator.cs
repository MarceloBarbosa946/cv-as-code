using CV.Core.Models;
using System.Net.Mail;

namespace CV.Core.Validation;

public sealed class ResumeValidator
{
    public IReadOnlyList<string> Validate(Resume resume)
    {
        ArgumentNullException.ThrowIfNull(resume);

        var errors = new List<string>();
        ValidatePersonalInfo(resume.PersonalInfo, errors);
        ValidateExperiences(resume.Experiences, errors);

        return errors;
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
    private static void ValidateExperiences(List<WorkExperience> experiences, List<string> errors)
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