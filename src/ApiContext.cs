
namespace Apipa;

internal sealed record ApiContext()
{
    public required Uri BaseUrl { get; set; }
    public required string Name { get; set; }
    public List<string> Endpoints { get; set; } = new();
    public AuthContext? AuthConfig { get; set; }
}
