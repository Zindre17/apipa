
namespace Apipa.Arguments;

internal sealed class NewApiAliasArgument : Argument<string>
{
    private const string name = "new-alias";

    public NewApiAliasArgument(StateHandler stateHandler) : base(name)
    {
        this.Validators.Add(result =>
        {
            var newApiAlias = result.GetRequiredValue(this);
            if (stateHandler.ListAliases().Any(alias => alias == newApiAlias))
            {
                result.AddError("Another alias with the same name already exists");
            }
        });
    }
}
