using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Subscription;

/// <summary>
/// The inputs of the Subscribe operation.
/// </summary>
public sealed record SubscribeRequest
{
    public required SoapActionAdobeCampaignClassicSubscriptionApi SoapAction { get; init; }
}
