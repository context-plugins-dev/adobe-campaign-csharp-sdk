using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Subscription;

/// <summary>
/// The inputs of the Unsubscribe operation.
/// </summary>
public sealed record UnsubscribeRequest
{
    public required SoapAction1AdobeCampaignClassicSubscriptionApi SoapAction { get; init; }
}
