
using System.Globalization;
using CV.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CV.Pdf.Generators;

public sealed class ResumePdfGenerator
{
    public void Generate(Resume resume, string outputPath)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var fullPath = Path.GetFullPath(outputPath);
        var directory = Path.GetDirectoryName(fullPath);

        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }

        Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(column =>
                {
                    column.Spacing(12);

                    column.Item().Column(header =>
                    {
                        header.Item()
                            .Text(resume.PersonalInfo.FullName)
                            .FontSize(24)
                            .Bold()
                            .FontColor(Colors.Blue.Darken3);

                        header.Item()
                            .Text(resume.PersonalInfo.Email);

                        if (!string.IsNullOrWhiteSpace(
                            resume.PersonalInfo.Phone))
                        {
                            header.Item().Text(resume.PersonalInfo.Phone);
                        }

                        if (!string.IsNullOrWhiteSpace(
                            resume.PersonalInfo.Location))
                        {
                            header.Item().Text(resume.PersonalInfo.Location);
                        }

                        if (!string.IsNullOrWhiteSpace(
                            resume.PersonalInfo.LinkedIn))
                        {
                            header.Item().Hyperlink(resume.PersonalInfo.LinkedIn)
                            .Text(resume.PersonalInfo.LinkedIn);
                        }

                        if (!string.IsNullOrWhiteSpace(
                            resume.PersonalInfo.GitHub))
                        {
                            header.Item().Hyperlink(resume.PersonalInfo.GitHub)
                            .Text(resume.PersonalInfo.GitHub);
                        }
                    });

                    if (!string.IsNullOrWhiteSpace(
                        resume.PersonalInfo.Summary))
                    {
                        AddSection(column, "PROFESSIONAL SUMMARY");

                        column.Item().Text(resume.PersonalInfo.Summary);
                    }

                    if (resume.Experiences.Count > 0)
                    {
                        AddSection(column, "PROFESSIONAL EXPERIENCE");

                        foreach (var experience in resume.Experiences)
                        {
                            column.Item().PaddingBottom(8).Column(item =>
                            {
                                item.Item()
                                    .Text(experience.Position)
                                    .Bold()
                                    .FontSize(11);

                                item.Item()
                                    .Text(experience.Company)
                                    .FontColor(Colors.Grey.Darken2);

                                var endDate = experience.IsCurrent
                                    ? "Present"
                                    : experience.EndDate?.ToString(
                                        "MMM yyyy",
                                        CultureInfo.InvariantCulture) ?? "Present";

                                item.Item()
                                    .PaddingTop(2)
                                    .Text(
                                        $"{experience.StartDate.ToString("MMM yyyy", CultureInfo.InvariantCulture)} - {endDate}")
                                    .FontSize(9)
                                    .FontColor(Colors.Grey.Darken1);

                                foreach (var responsibility in experience.Responsibilities)
                                {
                                    item.Item()
                                        .PaddingTop(3)
                                        .PaddingLeft(8)
                                        .Text($"• {responsibility}");
                                }
                            });
                        }
                    }

                    if (resume.Education.Count > 0)
                    {
                        AddSection(column, "EDUCATION");

                        foreach (var education in resume.Education)
                        {
                            column.Item().PaddingBottom(8).Column(item =>
                            {
                                item.Item()
                                    .Text(education.Degree)
                                    .Bold()
                                    .FontSize(11);

                                item.Item()
                                    .Text(education.Institution)
                                    .FontColor(Colors.Grey.Darken2);

                                var endDate = education.EndDate?.ToString(
                                    "MMM yyyy",
                                    CultureInfo.InvariantCulture) ?? "Present";

                                item.Item()
                                    .PaddingTop(2)
                                    .Text(
                                        $"{education.StartDate.ToString("MMM yyyy", CultureInfo.InvariantCulture)} - {endDate}")
                                    .FontSize(9)
                                    .FontColor(Colors.Grey.Darken1);
                            });
                        }
                    }

                    if (resume.Skills.Count > 0)
                    {
                        AddSection(column, "TECHNICAL SKILLS");

                        var skillGroups = resume.Skills.GroupBy(skill => string.IsNullOrWhiteSpace(skill.Category)
                        ? "Other" : skill.Category).OrderBy(group => group.Key);
                        
                        foreach (var group in skillGroups)
                        {
                            column.Item().Text(text =>
                            {
                                text.Span($"{group.Key}:").Bold();
                                text.Span(" ");

                                text.Span(string.Join(" • ",
                                    group.Select(skill => skill.Name)));
                            });
                        }
                    }

                    if (resume.Certifications.Count > 0)
                    {
                        AddSection(column, "CERTIFICATIONS");

                        foreach (var certification in resume.Certifications)
                        {
                            column.Item().PaddingBottom(8).Column(item =>
                            {
                                item.Item()
                                    .Text(certification.Name)
                                    .Bold()
                                    .FontSize(10);

                                if (!string.IsNullOrWhiteSpace(certification.Issuer))
                                {
                                    item.Item()
                                        .Text(certification.Issuer)
                                        .FontColor(Colors.Grey.Darken2);
                                }

                                if (certification.IssueDate.HasValue)
                                {
                                    item.Item()
                                        .PaddingTop(2)
                                        .Text(certification.IssueDate.Value.ToString(
                                            "MMM yyyy",
                                            CultureInfo.InvariantCulture))
                                        .FontSize(9)
                                        .FontColor(Colors.Grey.Darken1);
                                }
                            });
                        }
                    }
                });
            });
        }).GeneratePdf(fullPath);
    }

    private static void AddSection(
        ColumnDescriptor column,
        string title)
    {
        column.Item()
            .PaddingTop(12)
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .PaddingBottom(5)
            .Text(title)
            .FontSize(11)
            .Bold()
            .FontColor(Colors.Blue.Darken3);
    }
}
