using System.Text.Json;

namespace Apipa;

internal interface IStateProvider
{
    IEnumerable<string> ListStates();
    ApiContext LoadState(string apiContextName);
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

    public ApiContext LoadState(string apiContextName)
    {
        var configFileContent = File.ReadAllText(GetApiContextConfigFilePath(apiContextName));
        var apiContext = JsonSerializer.Deserialize<ApiContext>(configFileContent);
        if (apiContext is null)
        {
            throw new Exception("Unable to deserizalize apiContext");
        }
        return apiContext;
    }

    public void SaveState(ApiContext context)
    {
        var configFilePath = GetApiContextConfigFilePath(context.Name);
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

    private static void CreateApiContextFolder(string apiContextName)
        => Directory.CreateDirectory(GetApiContextPath(apiContextName));

    private static string GetHomeDirectory() => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    private static string GetWorkingDirectory() => Path.Join(GetHomeDirectory(), workingDirectoryName);

    private static string GetApiContextPath(string apiContextName)
        => Path.Join(GetWorkingDirectory(), apiContextName);

    private static string GetApiContextConfigFilePath(string apiContextName)
        => Path.Join(GetApiContextPath(apiContextName), configFileName);
}
