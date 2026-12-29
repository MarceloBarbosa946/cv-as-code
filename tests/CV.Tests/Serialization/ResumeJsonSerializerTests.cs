using CV.Core.Serialization;

namespace CV.Tests.Serialization;

public sealed class ResumeJsonSerializerTests
{
    private readonly ResumeJsonSerializer _serializer = new();

    [Fact]
    public void Deserialize_ShouldReturnResume_WhenJsonIsValid()
    {
        var json = """
        {
            "personalInfo": {
                "fullName": "Marcelo Barbosa",
                "email": "marcelo@email.com"
            }
        }
        """;

        var resume = _serializer.Deserialize(json);

        Assert.NotNull(resume);
        Assert.Equal("Marcelo Barbosa", resume.PersonalInfo.FullName);
        Assert.Equal("marcelo@email.com", resume.PersonalInfo.Email);
    }

    [Fact]
    public void Deserialize_ShouldThrowJsonException_WhenJsonIsInvalid()
    {
        var json = """
        {
            "personalInfo": {
                "fullName": "Marcelo Barbosa",
                "email": 
            }
        }
        """;

        Assert.Throws<System.Text.Json.JsonException>(() => _serializer.Deserialize(json));
    }
}
