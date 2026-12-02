using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP envelope containing a batch of real-time events for bulk transactional message processing.
/// </summary>
public record PushEventsRequest
{
    /// <summary>
    /// Array of rtEvent elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events")]
    public IReadOnlyList<RtEvent>? Events { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
