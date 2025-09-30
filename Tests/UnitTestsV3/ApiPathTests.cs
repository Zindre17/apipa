using System.Text.Json;
using System.Text.Json.Serialization;

namespace Apipa.UnitTests;

public class ApiPathTests
{
    [Fact]
    public void AddEndpoint()
    {
        // Arrange
        var apiPath = new ApiPaths();

        // Act
        apiPath.AddEndpoint("/{tenant}/sites");

        // Assert
        var rootNode = apiPath.RootNode;
        Assert.Single(rootNode.SubPaths ?? throw new Exception("No subpaths"));
        Assert.Equal("{tenant}", rootNode.SubPaths.Keys.Single());
        var tenantNode = rootNode.SubPaths["{tenant}"];
        Assert.Single(tenantNode.SubPaths ?? throw new Exception("No subpaths"));
        Assert.Equal("sites", tenantNode.SubPaths.Keys.Single());
    }

    [Fact]
    public void GetSubPathSuggestion()
    {
        var apiPath = new ApiPaths();

        apiPath.AddEndpoint("/test/value");
        apiPath.AddEndpoint("/best/value");
        apiPath.AddEndpoint("/best/other/value");

        var suggestion = apiPath.GetSubPathSuggestion("");
        Assert.Equal(["/test/", "/best/"], suggestion);

        suggestion = apiPath.GetSubPathSuggestion("/");
        Assert.Equal(["test/", "best/"], suggestion);

        suggestion = apiPath.GetSubPathSuggestion("wrong");
        Assert.Equal(["/test/", "/best/"], suggestion);

        suggestion = apiPath.GetSubPathSuggestion(" ");
        Assert.Equal(["/test/", "/best/"], suggestion);

        suggestion = apiPath.GetSubPathSuggestion("/be");
        Assert.Equal(["best/"], suggestion);

        suggestion = apiPath.GetSubPathSuggestion("/best");
        Assert.Equal(["/value/", "/other/"], suggestion);

        suggestion = apiPath.GetSubPathSuggestion("/best/value");
        Assert.Equal([], suggestion);
    }

    [Fact]
    public void SerializesAndDeserializes()
    {
        var apiPath = new ApiContext()
        {
            BaseUrl = new("http://test.com"),
            Name = "test",
        };
        apiPath.Endpoints.Add("/sub/value");

        var jsonOptions = new JsonSerializerOptions()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true,
        };
        var jsonString = JsonSerializer.Serialize(apiPath, jsonOptions);
        var deserializedApiContext = JsonSerializer.Deserialize<ApiContext>(jsonString, jsonOptions);
        var secondJsonString = JsonSerializer.Serialize(deserializedApiContext, jsonOptions);

        Assert.Equal(jsonString, secondJsonString);
    }

    [Fact]
    public void IsTerminal()
    {
        var apiPath = new ApiPaths();
        var rootNode = apiPath.RootNode;

        Assert.True(rootNode.IsTerminal());

        apiPath.AddEndpoint("/all/letters");

        Assert.False(rootNode.IsTerminal());
    }
}
