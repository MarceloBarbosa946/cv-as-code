
using CV.Core.IO;
using CV.Core.Serialization;
using CV.Core.Validation;
using CV.Pdf.Generators;

if (args.Length < 2)
{
    Console.WriteLine(
        "Usage: cv <resume.json> <output.pdf>");
    return;
}

var inputPath = args[0];
var outputPath = args[1];

var reader = new ResumeFileReader(
    new ResumeJsonSerializer());

try
{
    var resume = await reader.ReadAsync(inputPath);

    if (resume is null)
    {
        Console.WriteLine("Could not read resume data.");
        return;
    }

    var validator = new ResumeValidator();
    var errors = validator.Validate(resume);

    if (errors.Count > 0)
    {
        Console.WriteLine("Resume validation failed:");

        foreach (var error in errors)
        {
            Console.WriteLine($"- {error}");
        }

        return;
    }

    var generator = new ResumePdfGenerator();
    generator.Generate(resume, outputPath);

    Console.WriteLine("PDF generated successfully!");
    Console.WriteLine($"Output: {Path.GetFullPath(outputPath)}");
}
catch (FileNotFoundException)
{
    Console.WriteLine($"File not found: {inputPath}");
}
catch (DirectoryNotFoundException)
{
    Console.WriteLine($"Directory not found: {inputPath}");
}
catch (System.Text.Json.JsonException)
{
    Console.WriteLine("The provided JSON file is invalid.");
}
