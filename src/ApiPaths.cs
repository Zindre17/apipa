
namespace Apipa;

internal sealed class ApiPaths()
{
    public static ApiPaths FromContext(ApiContext context)
    {
        var paths = new ApiPaths();
        foreach (var path in context.Endpoints)
        {
            paths.AddEndpoint(path);
        }
        return paths;
    }

    public ApiPathNode RootNode { get; } = new() { Value = "/" };

    public void AddEndpoint(string endpoint)
    {
        var segments = endpoint.Split('/').Skip(1);
        var currentNode = RootNode;

        foreach (var segment in segments)
        {
            currentNode = currentNode.AddSubPath(segment);
        }
    }

    public string[] GetSubPathSuggestion(string typedSoFar)
    {
        var segments = typedSoFar.Split('/').Skip(1);
        var currentNode = RootNode;

        foreach (var segment in segments)
        {
            if (currentNode.TryGetSubPath(segment, out var nextNode) && nextNode is not null)
            {
                currentNode = nextNode;
            }
            else
            {
                return [.. currentNode.GetSubPaths().Where(subPath => subPath.Value.StartsWith(segment)).Select(subPath => subPath.Value + (subPath.IsTerminal() ? ' ' : '/'))];
            }
        }
        return [.. currentNode.GetSubPaths().Select(subPath => $"/{subPath.Value}/")];
    }
}
