using AdobeCampaign.Core.Models;
using AdobeCampaign.Servers;

namespace AdobeCampaign;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAdobeCampaignClassicDataManagementApi(string path) =>
        _options.DefaultAdobeCampaignClassicDataManagementApi.Resolve(_environment, path);
}
