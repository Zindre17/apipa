
namespace Apipa;

internal class StateHandler(IStateProvider stateProvider)
{
    public IEnumerable<string> ListAliases() => stateProvider.ListStates();

    public void CreateAlias(string alias, string baseUrl)
    {
        var newContext = new ApiContext
        {
            Name = alias,
            BaseUrl = baseUrl,
        };
        stateProvider.SaveState(newContext);
    }

    public void AddEndpoint(string alias, string path)
    {
        var apiContext = stateProvider.LoadState(alias);
        apiContext.Endpoints.Add(path);
        stateProvider.SaveState(apiContext);
    }

    public ApiContext GetAliasConfig(string alias) => stateProvider.LoadState(alias);

    public void SetAuthContext(string alias, AuthContext authContext)
    {
        var apiContext = GetAliasConfig(alias);
        apiContext.AuthConfig = authContext;
        stateProvider.SaveState(apiContext);
    }
}
