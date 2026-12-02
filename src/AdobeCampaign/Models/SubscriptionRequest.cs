using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP envelope containing the service name and recipient DOM element for subscribe/unsubscribe operations.
/// </summary>
public record SubscriptionRequest
{
    /// <summary>
    /// Internal name of the information service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// Recipient DOM element identifying the subscriber.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recipient")]
    public Recipient? Recipient { get; init; }

    /// <summary>
    /// Whether to create the recipient if not found (subscribe only).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("create")]
    public bool? Create { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
