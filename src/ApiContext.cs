
namespace Apipa;

public sealed record ApiContext()
{
    public required string BaseUrl { get; set; }
    public required string Name { get; set; }
    public List<string> Endpoints { get; set; } = new();
}

public sealed class ApiPaths()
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

    public ApiPathNode RootNode { get; } = new(){ Value = "/" };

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
                return [.. currentNode.GetSubPaths().Where(subPath => subPath.Value.StartsWith(segment)).Select(subPath => subPath.Value + (subPath.IsTerminal()? ' ' : '/'))];
            }
        }
        return [.. currentNode.GetSubPaths().Select(subPath => $"/{subPath.Value}/")];
    }
}

public sealed class ApiPathNode
{
    public required string Value { get; set; }

    public Dictionary<string, ApiPathNode>? SubPaths { get; set; }

    public bool IsTerminal() => !(SubPaths?.Any() ?? false);

    public bool TryGetSubPath(string subPath, out ApiPathNode? subPathNode)
    {
        SubPaths ??= new();
        return SubPaths.TryGetValue(subPath, out subPathNode);
    }

    public IEnumerable<ApiPathNode> GetSubPaths()
    {
        SubPaths ??= new();
        return SubPaths.Values;
    }

    public ApiPathNode AddSubPath(string subPath)
    {
        SubPaths ??= new();
        if (SubPaths.TryGetValue(subPath, out var existingNode))
        {
            return existingNode;
        }
        var newNode = new ApiPathNode(){ Value = subPath };
        SubPaths.Add(newNode.Value, newNode);
        return newNode;
    }
}
