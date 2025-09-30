
namespace Apipa;

internal class StateHandler(IStateProvider stateProvider)
{
    public IEnumerable<string> ListApiContexts() => stateProvider.ListStates();

    public void CreateApiContext(string apiContextName, string baseUrl)
    {
        var newContext = new ApiContext
        {
            Name = apiContextName,
            BaseUrl = baseUrl,
        };
        stateProvider.SaveState(newContext);
    }

    public void AddEndpoint(string apiContextName, string path)
    {
        var apiContext = stateProvider.LoadState(apiContextName);
        apiContext.Endpoints.Add(path);
        stateProvider.SaveState(apiContext);
    }

    public ApiContext GetApiContext(string apiContextName) => stateProvider.LoadState(apiContextName);

    public void SetAuthContext(string apiContextName, AuthContext authContext)
    {
        var apiContext = GetApiContext(apiContextName);
        apiContext.AuthConfig = authContext;
        stateProvider.SaveState(apiContext);
    }
}
