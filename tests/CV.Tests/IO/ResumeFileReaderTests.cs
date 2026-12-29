using CV.Core.IO;
using CV.Core.Serialization;

namespace CV.Tests.IO;

public sealed class ResumeFileReaderTests
{
    [Fact]
    public async Task ReadAsync_ShouldReturnResume_WhenFileExists()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var json = """
            {
                "personalInfo": {
                    "fullName": "Marcelo Barbosa",
                    "email": "marcelo@email.com"
                }
            }
            """;

            await File.WriteAllTextAsync(filePath, json);

            var reader = new ResumeFileReader(
                new ResumeJsonSerializer());

            var resume = await reader.ReadAsync(filePath);

            Assert.NotNull(resume);
            Assert.Equal("Marcelo Barbosa", resume.PersonalInfo.FullName);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task ReadAsync_ShouldThrowFileNotFoundException_WhenFileDoesNotExist()
    {
        var filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.json");

        var reader = new ResumeFileReader(
            new ResumeJsonSerializer());

        await Assert.ThrowsAsync<FileNotFoundException>(
            () => reader.ReadAsync(filePath));
    }
}