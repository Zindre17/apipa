
namespace Apipa.Commands;

internal class AddCommand : Command
{
    private const string name = "add";
    private const string description = "Used for adding/setting various configs for an api alias";

    private AddEndpointCommand addEndpointCommand;

    public AddCommand(StateHandler stateHandler) : base(name, description)
    {
        this.addEndpointCommand = new(stateHandler);
        this.Add(addEndpointCommand);
    }
}
