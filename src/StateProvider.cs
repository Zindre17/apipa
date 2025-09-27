using System.Text.Json;

namespace Apipa;

internal interface IStateProvider
{
    IEnumerable<string> ListStates();
    ApiContext LoadState(string alias);
    void SaveState(ApiContext context);
}

internal class FileStateProvider : IStateProvider
{
    private const string workingDirectoryName = ".apipa";
    private const string configFileName = "config.json";

    public IEnumerable<string> ListStates()
        => Directory.GetDirectories(GetWorkingDirectory())
               .Select(dir => new DirectoryInfo(dir).Name)
               .OfType<string>();

    public ApiContext LoadState(string alias)
    {
        var configFileContent = File.ReadAllText(GetAliasConfigFilePath(alias));
        var apiContext = JsonSerializer.Deserialize<ApiContext>(configFileContent);
        if (apiContext is null)
        {
            throw new Exception("Unable to deserizalize apiContext");
        }
        return apiContext;
    }

    public void SaveState(ApiContext context)
    {
        var configFilePath = GetAliasConfigFilePath(context.Name);
        File.WriteAllText(configFilePath, JsonSerializer.Serialize(context));
    }

    private static void EnsureWorkingDirectoryExists()
    {
        var workingDirectory = GetWorkingDirectory();
        if (Directory.Exists(workingDirectory) is false)
        {
            Directory.CreateDirectory(workingDirectory);
        }
    }

    private static void CreateAliasFolder(string alias) => Directory.CreateDirectory(GetAliasPath(alias));

    private static string GetHomeDirectory() => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private static string GetWorkingDirectory() => Path.Join(GetHomeDirectory(), workingDirectoryName);
    private static string GetAliasPath(string alias) => Path.Join(GetWorkingDirectory(), alias);
    private static string GetAliasConfigFilePath(string alias) => Path.Join(GetAliasPath(alias), configFileName);
}
