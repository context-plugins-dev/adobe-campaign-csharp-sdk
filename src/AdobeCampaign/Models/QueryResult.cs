using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP response containing query result set as XML elements matching the target schema structure.
/// </summary>
public record QueryResult
{
    /// <summary>
    /// Collection of result records matching the query criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resultSet")]
    public object? ResultSet { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
