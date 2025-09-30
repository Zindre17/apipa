
namespace Apipa.UnitTestsV3;

public class UriTests
{
    [Fact]
    public void SupportsPaths()
    {
        var path = new Uri("/root/ok");
        Assert.NotNull(path);
    }

    [Fact]
    public void DoesNotSupportPathWithoutStartingSlash()
    {
        Assert.ThrowsAny<Exception>(() => new Uri("root/not/ok"));
    }
}
