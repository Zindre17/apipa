
namespace Apipa;

internal sealed class ApiPathNode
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
        var newNode = new ApiPathNode() { Value = subPath };
        SubPaths.Add(newNode.Value, newNode);
        return newNode;
    }
}
