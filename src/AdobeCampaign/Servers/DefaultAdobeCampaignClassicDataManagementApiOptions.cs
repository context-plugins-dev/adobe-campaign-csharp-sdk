using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Servers;

public class DefaultAdobeCampaignClassicDataManagementApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [TemplateParam.ForServer("instance", Production.Instance)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{instance}.campaign.adobe.com";
        public string Instance { get; set; } = "YOUR_INSTANCE";
    }
}
