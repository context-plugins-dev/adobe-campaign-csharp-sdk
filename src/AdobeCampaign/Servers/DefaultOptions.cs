using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [TemplateParam.ForServer("ORGANIZATION", Production.Organization)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://mc.adobe.io/{ORGANIZATION}/campaign";
        public string Organization { get; set; } = "YOUR_ORG_ID";
    }
}
