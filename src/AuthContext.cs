using System.Text.Json;

namespace Apipa;

internal class AuthContext
{
    public required Uri Authority { get; set; }
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public string Scopes { get; set; } = string.Empty;
    public AuthTicket? LastTicket { get; set; }

    public bool NeedsNewTicket()
    {
        if (LastTicket is null) return true;
        return LastTicket.IsExpired();
    }

    private const string wellKnownEndpoint = "/.well-known/openid-configuration";

    public void RefreshTicket()
    {
        using var client = SetUpHttpClient();
        var discoveryInfo = FetchDiscoveryInfo(client);
        if (discoveryInfo.SupportsClientCredentialsGrantType() is false)
        {
            throw new Exception("Authority does not support grant type client credentials");
        }

        var newTicket = FetchNewTicket(client, discoveryInfo);
        LastTicket = newTicket;
    }

    private HttpClient SetUpHttpClient()
    {
        var client = new HttpClient();
        client.BaseAddress = Authority;
        return client;
    }

    private DiscoveryInfo FetchDiscoveryInfo(HttpClient client)
    {
        var response = client.GetAsync(wellKnownEndpoint).GetAwaiter().GetResult();
        if (response.IsSuccessStatusCode is false)
        {
            throw new Exception($"Unable to fetch discovery info at {Authority}{wellKnownEndpoint}\nStatus: {response.StatusCode}");
        }

        var contentString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

        return JsonSerializer.Deserialize<DiscoveryInfo>(contentString)
            ?? throw new Exception($"Unable to deserialize discovery info.\nContent:{contentString}");
    }

    private AuthTicket FetchNewTicket(HttpClient client, DiscoveryInfo discovery)
    {
        var payload = new FormUrlEncodedContent(
        [
            new("grant_type", DiscoveryInfo.grantTypeClientCredentials),
            new("scope", Scopes),
            new("client_id", ClientId),
            new("client_secret", ClientSecret),
        ]);

        var fetchTime = DateTime.Now;
        var response = client.PostAsync(discovery.token_endpoint.AbsolutePath, payload).GetAwaiter().GetResult();
        var contentString = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

        if (response.IsSuccessStatusCode is false)
        {
            throw new Exception($"Failed to fetch new tokens.\nStatus:{response.StatusCode}\nContent:{contentString}");
        }
        var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(contentString)
            ?? throw new Exception($"Unable to deserialize token response.\nContent:{contentString}");
        return new()
        {
            AccessToken = tokenResponse.access_token,
            ValidUntil = fetchTime.AddSeconds(tokenResponse.expires_in),
        };
    }
}
