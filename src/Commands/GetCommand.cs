using Apipa.Arguments;

namespace Apipa.Commands;

internal sealed class GetCommand : Command
{
    private const string name = "get";
    private const string description = "Send GET request";

    private ExistingApiContextArgument apiContextArgument;
    private PathArgument pathArgument = new();

    public GetCommand(StateHandler stateHandler, HttpClient client) : base(name, description)
    {
        this.apiContextArgument = new(stateHandler);
        this.Add(apiContextArgument);
        this.Add(pathArgument);

        pathArgument.CompletionSources.Add(context =>
        {
            var argTokens = context.ParseResult.Tokens.Skip(1).ToList(); //skip 'get'
            if (!argTokens.Any())
            {
                return [];
            }
            var apiContextNameArg = argTokens.First().Value;
            if (!stateHandler.ListApiContexts().Any(apiContextName => apiContextName == apiContextNameArg))
            {
                return ["noApi"];
            }
            var apiContext = stateHandler.GetApiContext(apiContextNameArg);
            var currentPath = argTokens.Count > 1 ? argTokens[1].Value : "";
            var paths = ApiPaths.FromContext(apiContext);
            return paths.GetSubPathSuggestion(currentPath);
        });

        this.SetAction(parseResult =>
        {
            var apiContextName = parseResult.GetRequiredValue(apiContextArgument);
            var apiContext = stateHandler.GetApiContext(apiContextName);
            if (apiContext.AuthConfig is AuthContext authContext)
            {
                if (authContext.NeedsNewTicket()) authContext.RefreshTicket();

                client.DefaultRequestHeaders.Authorization = new(
                    "Bearer", authContext.LastTicket?.AccessToken
                        ?? throw new ArgumentNullException(nameof(authContext.LastTicket)));
            }

            client.BaseAddress = new(apiContext.BaseUrl);
            var path = parseResult.GetRequiredValue(pathArgument);

            try
            {
                var result = client.GetAsync(path).GetAwaiter().GetResult();
                Console.WriteLine($"Status: {result.StatusCode}");
                Console.WriteLine($"Response:\n{result.Content.ReadAsStringAsync().GetAwaiter().GetResult()}");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"{name}: Unable to complete request to {path} in context of {apiContextName}\n{e.Message}");
                return 1;
            }
            return 0;
        });

    }
}
