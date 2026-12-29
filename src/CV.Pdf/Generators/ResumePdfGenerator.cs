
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

                    // Personal information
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
                            header.Item().Text(resume.PersonalInfo.LinkedIn);
                        }

                        if (!string.IsNullOrWhiteSpace(
                            resume.PersonalInfo.GitHub))
                        {
                            header.Item().Text(resume.PersonalInfo.GitHub);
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
                            column.Item().Column(item =>
                            {
                                item.Item()
                                    .Text($"{experience.Position} | {experience.Company}")
                                    .Bold();

                                var endDate = experience.IsCurrent
                                    ? "Present"
                                    : experience.EndDate?.ToString(
                                        "MMM yyyy",
                                        CultureInfo.InvariantCulture) ?? "Present";

                                item.Item()
                                    .Text($"{experience.StartDate.ToString("MMM yyyy", CultureInfo.InvariantCulture)} - {endDate}")
                                    .FontColor(Colors.Grey.Darken1);

                                foreach (var responsibility in experience.Responsibilities)
                                {
                                    item.Item()
                                        .PaddingLeft(10)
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
                            column.Item().Column(item =>
                            {
                                item.Item()
                                    .Text(education.Degree)
                                    .Bold();

                                item.Item().Text(education.Institution);
                            });
                        }
                    }

                    if (resume.Skills.Count > 0)
                    {
                        AddSection(column, "TECHNICAL SKILLS");

                        column.Item().Text(text =>
                        {
                            text.Span(string.Join(
                                " • ",
                                resume.Skills.Select(skill => skill.Name)));
                        });
                    }

                    if (resume.Certifications.Count > 0)
                    {
                        AddSection(column, "CERTIFICATIONS");

                        foreach (var certification in resume.Certifications)
                        {
                            column.Item()
                                .Text(certification.Name)
                                .Bold();

                            if (!string.IsNullOrWhiteSpace(certification.Issuer))
                            {
                                column.Item().Text(certification.Issuer);
                            }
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
            .PaddingTop(8)
            .BorderBottom(1)
            .BorderColor(Colors.Blue.Darken2)
            .PaddingBottom(4)
            .Text(title)
            .FontSize(12)
            .Bold()
            .FontColor(Colors.Blue.Darken2);
    }
}
