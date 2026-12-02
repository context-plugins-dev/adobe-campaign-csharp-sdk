using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Models;

public record QueryDef
{
    /// <summary>
    /// Target schema name (e.g., nms:recipient, nms:delivery).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public string? Schema { get; init; }

    /// <summary>
    /// Query operation type. get returns single record (error if missing), getIfExists returns single or null, select returns multiple records, count returns record count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operation")]
    public OperationAdobeCampaignClassicQueryDefinitionApi? Operation { get; init; }

    /// <summary>
    /// Maximum number of records to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineCount")]
    public int? LineCount { get; init; }

    /// <summary>
    /// Starting offset for pagination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startLine")]
    public int? StartLine { get; init; }

    /// <summary>
    /// Field selection using XPath node elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("select")]
    public object? Select { get; init; }

    /// <summary>
    /// WHERE conditions using condition elements with expr attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("where")]
    public object? Where { get; init; }

    /// <summary>
    /// ORDER BY clause with sortNode elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderBy")]
    public object? OrderBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
