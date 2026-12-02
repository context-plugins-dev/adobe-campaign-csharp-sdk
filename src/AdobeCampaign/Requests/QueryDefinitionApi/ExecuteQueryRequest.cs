using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.QueryDefinitionApi;

/// <summary>
/// The inputs of the ExecuteQuery operation.
/// </summary>
public sealed record ExecuteQueryRequest
{
    public required SoapActionAdobeCampaignClassicQueryDefinitionApi SoapAction { get; init; }
}
