using Apipa.Arguments;

namespace Apipa.Commands;

internal sealed class NewCommand : Command
{
    private const string name = "new";
    private const string description = "Create new api context";

    private NewApiAliasArgument newApiAliasArgument;
    private PathArgument pathArgument = new();

    public NewCommand(StateHandler stateHandler) : base(name, description)
    {
        this.newApiAliasArgument = new(stateHandler);
        this.Add(newApiAliasArgument);
        this.Add(pathArgument);

        this.SetAction(parseResult =>
        {
            var newApiAlias = parseResult.GetRequiredValue(newApiAliasArgument);
            var baseUrl = parseResult.GetRequiredValue(pathArgument);
            stateHandler.CreateAlias(newApiAlias, baseUrl);

            return 0;
        });
    }
}
