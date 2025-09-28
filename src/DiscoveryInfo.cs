
namespace Apipa;

internal class DiscoveryInfo
{
    public required Uri issuer { get; init; }
    public required Uri authorization_endpoint { get; init; }
    public required Uri token_endpoint { get; init; }
    public required Uri jwks_uri { get; init; }
    public required string[] grant_types_supported { get; init; }
    public required string[] response_types_supported { get; init; }
    public required string[] response_modes_supported { get; init; }
    public required string[] scopes_supported { get; init; }
    public required string[] claims_supported { get; init; }
    public required string[] id_token_signing_alg_values_supported { get; init; }
    public required string[] code_challenge_methods_supported { get; init; }
    public required string[] subject_types_supported { get; init; }
    public required string[] token_endpoint_auth_methods_supported { get; init; }
    public required bool claims_parameter_supported { get; init; }
    public required bool request_parameter_supported { get; init; }
    public required bool request_uri_parameter_supported { get; init; }

    public const string grantTypeClientCredentials = "client_credentials";
    public bool SupportsClientCredentialsGrantType() => grant_types_supported.Contains(grantTypeClientCredentials);
}
