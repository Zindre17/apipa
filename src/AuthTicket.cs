
namespace Apipa;

internal class AuthTicket
{
    public required string AccessToken { get; set; }
    public required DateTime ValidUntil { get; set; }

    public bool IsExpired() => ValidUntil <= DateTime.Now;
}
