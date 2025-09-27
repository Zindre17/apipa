
namespace Apipa.Options;

internal class AuthorityOption : Option<Uri>
{
    private const string name = "--authority";

    public AuthorityOption() : base(name)
    {
        this.CustomParser = result =>
        {
            try
            {
                return new Uri(result.Tokens.First().Value);
            }
            catch (Exception e)
            {
                result.AddError($"{name}: unable to parse option as Uri.\n{e.Message}");
                return null;
            }
        };
    }
}
