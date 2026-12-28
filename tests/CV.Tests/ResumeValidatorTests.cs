using CV.Core.Models;
using CV.Core.Validation;

namespace CV.Tests.Validation;

public sealed class ResumeValidatorTests
{
    private readonly ResumeValidator _validator = new();

    [Fact]
    public void Validate_ShouldReturnNoErrors_WhenResumeIsValid()
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "Marcelo Barbosa",
                Email = "marcelo@email.com"
            },
            Experiences =
            [
                new WorkExperience
                {
                    Company = "Company A",
                    Position = "Software Engineer",
                    StartDate = new DateOnly(2023, 7, 1),
                    EndDate = new DateOnly(2026, 1, 1)
                }
            ]
        };

        var errors = _validator.Validate(resume);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_ShouldReturnErrors_WhenPersonalInfoIsMissing()
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "",
                Email = ""
            }
        };

        var errors = _validator.Validate(resume);

        Assert.Contains("Full name is required.", errors);
        Assert.Contains("Email is required.", errors);
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenExperienceHasInvalidDateRange()
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "Marcelo Barbosa",
                Email = "marcelo@email.com"
            },
            Experiences =
            [
                new WorkExperience
                {
                    Company = "Company A",
                    Position = "Software Engineer",
                    StartDate = new DateOnly(2025, 1, 1),
                    EndDate = new DateOnly(2024, 1, 1)
                }
            ]
        };

        var errors = _validator.Validate(resume);

        Assert.Contains(
            "Invalid date range for Company A.",
            errors);
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenCurrentExperienceHasEndDate()
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "Marcelo Barbosa",
                Email = "marcelo@email.com"
            },
            Experiences =
            [
                new WorkExperience
                {
                    Company = "Company A",
                    Position = "Software Engineer",
                    StartDate = new DateOnly(2023, 7, 1),
                    EndDate = new DateOnly(2025, 1, 1),
                    IsCurrent = true
                }
            ]
        };

        var errors = _validator.Validate(resume);

        Assert.Contains(
            "Current experience at Company A cannot have an end date.",
            errors);
    }


    [Theory]
    [InlineData("", "Email")]
    [InlineData("   ", "Email")]
    [InlineData("Marcelo", "")]
    [InlineData("Marcelo", "   ")]
    public void Validate_ShouldReturnErrors_WhenPersonalInfoContainsEmptyFields(
        string fullName,
        string email)
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = fullName,
                Email = email
            }
        };

        var errors = _validator.Validate(resume);

        if (string.IsNullOrWhiteSpace(fullName))
            Assert.Contains("Full name is required.", errors);

        if (string.IsNullOrWhiteSpace(email))
            Assert.Contains("Email is required.", errors);
    }

    [Theory]
    [InlineData("", "Software Engineer")]
    [InlineData("   ", "Software Engineer")]
    [InlineData("Company A", "")]
    [InlineData("Company A", "   ")]
    public void Validate_ShouldReturnErrors_WhenExperienceContainsEmptyFields(
        string company,
        string position)
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "Marcelo Barbosa",
                Email = "marcelo@email.com"
            },
            Experiences =
            [
                new WorkExperience
                {
                    Company = company,
                    Position = position,
                    StartDate = new DateOnly(2023, 7, 1)
                }
            ]
        };

        var errors = _validator.Validate(resume);

        if (string.IsNullOrWhiteSpace(company))
            Assert.Contains("Company name is required.", errors);

        if (string.IsNullOrWhiteSpace(position))
            Assert.Contains("Job position is required.", errors);
    }

    [Fact]
    public void Validate_ShouldThrowArgumentNullException_WhenResumeIsNull()
    {
        Assert.Throws<ArgumentNullException>(
            () => _validator.Validate(null!));
    }
    [Theory]
    [InlineData("marcelo")]
    [InlineData("marcelo@")]
    [InlineData("@email.com")]
    [InlineData("marcelo@email")]
    [InlineData("marcelo @email.com")]
    public void Validate_ShouldReturnError_WhenEmailFormatIsInvalid(string email)
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "Marcelo Barbosa",
                Email = email
            }
        };

        var errors = _validator.Validate(resume);

        Assert.Contains("E-mail format is invalid.", errors);
    }

    [Theory]
    [InlineData("marcelo@email.com")]
    [InlineData("marcelo.barbosa@empresa.com.br")]
    public void Validate_ShouldAcceptValidEmailFormats(string email)
    {
        var resume = new Resume
        {
            PersonalInfo = new PersonalInfo
            {
                FullName = "Marcelo Barbosa",
                Email = email
            }
        };

        var errors = _validator.Validate(resume);

        Assert.DoesNotContain("Email format is invalid.", errors);
    }

}
