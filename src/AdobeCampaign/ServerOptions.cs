using AdobeCampaign.Servers;

namespace AdobeCampaign;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAdobeCampaignClassicDataManagementApiOptions DefaultAdobeCampaignClassicDataManagementApi { get; set; } = new();
}
