using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.RealTimeEvents;

/// <summary>
/// The inputs of the PushEvent operation.
/// </summary>
public sealed record PushEventOperationRequest
{
    public required SoapActionAdobeCampaignClassicRealTimeEventsApi SoapAction { get; init; }
}
