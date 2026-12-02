using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Delivery;

/// <summary>
/// The inputs of the DeliveryPrepareAndStart operation.
/// </summary>
public sealed record DeliveryPrepareAndStartRequest
{
    public required SoapActionAdobeCampaignClassicDeliveryApi SoapAction { get; init; }
}
