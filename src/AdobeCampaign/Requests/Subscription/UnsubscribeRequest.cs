using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Subscription;

/// <summary>
/// The inputs of the Unsubscribe operation.
/// </summary>
public sealed record UnsubscribeRequest
{
    public required SoapActionUnsubscribe SoapAction { get; init; }
}
