
namespace Apipa.Arguments;

internal sealed class PathArgument : Argument<string>
{
    private const string name = "path";

    public PathArgument() : base(name)
    {
    }
}
