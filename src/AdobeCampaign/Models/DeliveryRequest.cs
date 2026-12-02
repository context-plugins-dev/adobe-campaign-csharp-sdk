using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP envelope containing the delivery internal name or ID for preparation and sending operations.
/// </summary>
public record DeliveryRequest
{
    /// <summary>
    /// Internal ID of the delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryId")]
    public int? DeliveryId { get; init; }

    /// <summary>
    /// Internal name of the delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryName")]
    public string? DeliveryName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
