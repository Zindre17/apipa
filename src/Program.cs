// Possible actions
// - create new api context
//     - use open API spec as template?
//     - base url
//     - alias for use on cli
// - build a request interactively
//   - define possible alternatives
//     - endpoint to populate values
//     - function to choose display value and value to use in request
// - configure auth
//   - auto-refresh when expired token
// Example usage
// $ api new <alias> <baseUrl>
// $ api <alias> auth -> enter interactive auth setup
//   - auth server?
//   - client id
//   - client secret
//   - code flow?
//   - expand to more auth options? (api key, etc.)
// $ api <alias> [GET|POST|PUT|DELETE] /some/<assistedValue>/path
// apipa add-endpoint akvapi /{tenant}/sites
// apipa add-endpoint <alias> <api-path>
// apipa tab-complete tenant manual|endpoint
// apipa add endpoint akvapi GET /{tenant}/sites
// apipa add endpoint akvapi GET /{tenant}/sites/{siteId}/feedings
// apipa get akvapi /salmar/sites/finnvika/feedings
// apipa get|put|post|delete <alias> <endpoint>
// apipa add tab-complete manual akvapi {tenant} salmar=salmar
// apipa add tab-complete endpoint akvapi {siteId} /{tenant}/sites
using Apipa;
using Apipa.Commands;

RootCommand rootCommand = new();
var stateProvider = new FileStateProvider();
var stateHandler = new StateHandler(stateProvider);
using var client = new HttpClient();

rootCommand.Subcommands.Add(new NewCommand(stateHandler));
rootCommand.Subcommands.Add(new GetCommand(stateHandler, client));
rootCommand.Subcommands.Add(new AddCommand(stateHandler));

return rootCommand.Parse(args).Invoke();

