using System;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("ORGANIZATION", Production.Organization)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://mc.adobe.io/{ORGANIZATION}/campaign";
        public string Organization { get; set; } = "YOUR_ORG_ID";
    }
}
