using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.RealTimeEvents;

/// <summary>
/// The inputs of the PushEvents operation.
/// </summary>
public sealed record PushEventsOperationRequest
{
    public required SoapAction1AdobeCampaignClassicRealTimeEventsApi SoapAction { get; init; }
}
