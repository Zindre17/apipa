using Apipa.Arguments;

namespace Apipa.Commands;

internal sealed class GetCommand : Command
{
    private const string name = "get";
    private const string description = "Send GET request";

    private ExistingAliasArgument existingAliasArgument;
    private PathArgument pathArgument = new();

    public GetCommand(StateHandler stateHandler) : base(name, description)
    {
        this.existingAliasArgument = new(stateHandler);
        this.Add(existingAliasArgument);
        this.Add(pathArgument);

        pathArgument.CompletionSources.Add(context =>
        {
            var argTokens = context.ParseResult.Tokens.Skip(1).ToList(); //skip 'get'
            if (!argTokens.Any())
            {
                return [];
            }
            var aliasArg = argTokens.First().Value;
            if (!stateHandler.ListAliases().Any(alias => alias == aliasArg))
            {
                return ["noApi"];
            }
            var apiContext = stateHandler.GetAliasConfig(aliasArg);
            var currentPath = argTokens.Count > 1 ? argTokens[1].Value : "";
            var paths = ApiPaths.FromContext(apiContext);
            return paths.GetSubPathSuggestion(currentPath);
        });

        this.SetAction(parseResult => 1);

    }
}
