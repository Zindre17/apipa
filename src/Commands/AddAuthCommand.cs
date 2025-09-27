using Apipa.Arguments;
using Apipa.Options;

namespace Apipa.Commands;

internal class AddAuthCommand : Command
{
    private const string name = "auth";
    private const string description = "Used to add authentication configuration for an api";

    private AuthorityOption authorityOption;
    private ClientIdOption clientIdOption;
    private ClientSecretOption clientSecretOption;

    private ExistingAliasArgument apiArgument;

    public AddAuthCommand(StateHandler stateHandler) : base(name, description)
    {
        this.authorityOption = new() { Required = true };
        this.clientIdOption = new();
        this.clientSecretOption = new();

        this.apiArgument = new(stateHandler);

        this.Add(authorityOption);
        this.Add(clientIdOption);
        this.Add(clientSecretOption);
        this.Add(apiArgument);

        this.SetAction(parseResult =>
        {
            var authority = parseResult.GetRequiredValue(authorityOption);
            var clientId = parseResult.GetRequiredValue(clientIdOption);
            var clientSecret = parseResult.GetRequiredValue(clientSecretOption);

            var authContext = new AuthContext
            {
                Authority = authority,
                ClientId = clientId,
                ClientSecret = clientSecret,
            };

            var apiAlias = parseResult.GetRequiredValue(apiArgument);
            stateHandler.SetAuthContext(apiAlias, authContext);
        });
    }
}
