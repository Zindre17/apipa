using Apipa.Arguments;

namespace Apipa.Commands;

internal class AddEndpointCommand : Command
{
    private const string name = "endpoint";
    private const string description = "Add an endpoint definition to an api";

    private ExistingApiContextArgument apiContextArgument;
    private PathArgument pathArgument = new();

    public AddEndpointCommand(StateHandler stateHandler) : base(name, description)
    {
        this.apiContextArgument = new(stateHandler);

        this.Add(apiContextArgument);
        this.Add(pathArgument);

        this.SetAction(parseResult =>
        {
            var api = parseResult.GetRequiredValue(apiContextArgument);
            var path = parseResult.GetRequiredValue(pathArgument);

            stateHandler.AddEndpoint(api, path);
        });
    }
}
