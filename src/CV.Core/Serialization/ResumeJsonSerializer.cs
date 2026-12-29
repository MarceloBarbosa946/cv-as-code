using System.Text.Json;
using System.Text.Json.Serialization;
using CV.Core.Models;

namespace CV.Core.Serialization;

public sealed class ResumeJsonSerializer
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        },
        WriteIndented = true
    };

    public Resume? Deserialize(string json)
    {
        return JsonSerializer.Deserialize<Resume>(json, _options);
    }
}
