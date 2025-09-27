
namespace Apipa.Arguments;

internal class ExistingAliasArgument : Argument<string>
{
    private const string name = "alias";

    public ExistingAliasArgument(StateHandler stateHandler) : base(name)
    {
        this.CompletionSources.Add(_ => stateHandler.ListAliases());
    }
}
