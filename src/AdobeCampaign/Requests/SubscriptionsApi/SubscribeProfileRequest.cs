using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.SubscriptionsApi;

/// <summary>
/// The inputs of the SubscribeProfile operation.
/// </summary>
public sealed record SubscribeProfileRequest
{
    /// <summary>
    /// The unique PKEY identifier of the resource.
    /// </summary>
    public required string Pkey { get; init; }

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }

    public required SubscriptionRequestAdobeCampaignStandardSubscriptionsApi Body { get; init; }
}
