using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// Information about the authenticated session.
/// </summary>
public record SessionInfo
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverInfo")]
    public string? ServerInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
