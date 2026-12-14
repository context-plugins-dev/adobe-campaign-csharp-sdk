using System;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Servers;

public class DefaultAdobeCampaignClassicDataManagementApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("instance", Production.Instance)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{instance}.campaign.adobe.com";
        public string Instance { get; set; } = "YOUR_INSTANCE";
    }
}
