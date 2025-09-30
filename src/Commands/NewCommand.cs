using Apipa.Arguments;

namespace Apipa.Commands;

internal sealed class NewCommand : Command
{
    private const string name = "new";
    private const string description = "Create new api context";

    private NewApiContextArgument newApiContextArgument;
    private PathArgument pathArgument = new();

    public NewCommand(StateHandler stateHandler) : base(name, description)
    {
        this.newApiContextArgument = new(stateHandler);
        this.Add(newApiContextArgument);
        this.Add(pathArgument);

        this.SetAction(parseResult =>
        {
            var newApiContext = parseResult.GetRequiredValue(newApiContextArgument);
            var baseUrl = parseResult.GetRequiredValue(pathArgument);
            stateHandler.CreateApiContext(newApiContext, baseUrl);

            return 0;
        });
    }
}
