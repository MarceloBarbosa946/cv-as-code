using CV.Core.Models;
using CV.Core.Serialization;

namespace CV.Core.IO;

public sealed class ResumeFileReader
{
    private readonly ResumeJsonSerializer _serializer;

    public ResumeFileReader(ResumeJsonSerializer serializer)
    {
        _serializer = serializer;
    }

    public async Task<Resume?> ReadAsync(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath);

        return _serializer.Deserialize(json);
    }
}