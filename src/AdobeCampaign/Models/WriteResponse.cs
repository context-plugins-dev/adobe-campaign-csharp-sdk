using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP response confirming the write operation. Returns the primary key of the affected record for insert operations.
/// </summary>
public record WriteResponse
{
    /// <summary>
    /// Primary key of the created or modified record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryKey")]
    public string? PrimaryKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
