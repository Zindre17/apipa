
namespace Apipa.Arguments;

public class UrlArgument : Argument<Uri>
{
    private const string name = "url";

    public UrlArgument() : base(name)
    {
        this.CustomParser = result =>
        {
            try
            {
                var potentialUrl = result.Tokens.First().Value;
                return potentialUrl.StartsWith("http") ? new(potentialUrl) : new("https://" + potentialUrl);
            }
            catch (Exception e)
            {
                result.AddError($"Unable to parse url.\nError:{e.Message}");
            }
            return null;
        };
    }
}
