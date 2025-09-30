
namespace Apipa.Arguments;

internal sealed class NewApiContextArgument : Argument<string>
{
    private const string name = "api-context-name";

    public NewApiContextArgument(StateHandler stateHandler) : base(name)
    {
        this.Validators.Add(result =>
        {
            var newApiContext = result.GetRequiredValue(this);
            if (stateHandler.ListApiContexts().Any(apiContextName => apiContextName == newApiContext))
            {
                result.AddError("Another api context with the same name already exists");
            }
        });
    }
}
