
namespace Apipa.Arguments;

internal class ExistingApiContextArgument : Argument<string>
{
    private const string name = "api-context-name";

    public ExistingApiContextArgument(StateHandler stateHandler) : base(name)
    {
        this.CompletionSources.Add(_ => stateHandler.ListApiContexts());
    }
}
