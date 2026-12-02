using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Delivery;

/// <summary>
/// The inputs of the SubmitDelivery operation.
/// </summary>
public sealed record SubmitDeliveryRequest
{
    public required SoapAction1AdobeCampaignClassicDeliveryApi SoapAction { get; init; }
}
