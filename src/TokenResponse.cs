
namespace Apipa;

internal class TokenResponse
{
    public required string access_token { get; init; }
    public required string token_type { get; init; }
    public required int expires_in { get; init; }
}
