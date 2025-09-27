
namespace Apipa;

internal class AuthContext
{
    public required Uri Authority { get; set; }
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public string Scopes { get; set; } = string.Empty;
}
