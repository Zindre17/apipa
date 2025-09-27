using Apipa.Arguments;

namespace Apipa.Commands;

internal class AddEndpointCommand : Command
{
    private const string name = "endpoint";
    private const string description = "Add an endpoint definition to an api";

    private ExistingAliasArgument apiArgument;
    private PathArgument pathArgument = new();

    public AddEndpointCommand(StateHandler stateHandler) : base(name, description)
    {
        this.apiArgument = new(stateHandler);

        this.Add(apiArgument);
        this.Add(pathArgument);

        this.SetAction(parseResult =>
        {
            var api = parseResult.GetRequiredValue(apiArgument);
            var path = parseResult.GetRequiredValue(pathArgument);

            stateHandler.AddEndpoint(api, path);
        });
    }
}
