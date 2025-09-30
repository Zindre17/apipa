// Possible actions
// - [x] create new api context
//     - [ ] use open API spec as template?
//     - [x] base url
//     - [x] name for use on cli
// - [ ] build a request interactively
//   - define possible alternatives
//     - endpoint to populate values
//     - function to choose display value and value to use in request
// - [x] configure auth
//   - [x] auto-refresh when expired token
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

