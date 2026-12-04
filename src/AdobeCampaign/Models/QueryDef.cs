using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Extensions;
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
    public IReadOnlyDictionary<string, JsonElement>? Select
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// WHERE conditions using condition elements with expr attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("where")]
    public IReadOnlyDictionary<string, JsonElement>? Where
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// ORDER BY clause with sortNode elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderBy")]
    public IReadOnlyDictionary<string, JsonElement>? OrderBy
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryDef? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schema.ValueEquals(other.Schema)
            && Operation.ValueEquals(other.Operation)
            && LineCount.ValueEquals(other.LineCount)
            && StartLine.ValueEquals(other.StartLine)
            && Select.ValueEquals(other.Select)
            && Where.ValueEquals(other.Where)
            && OrderBy.ValueEquals(other.OrderBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schema);
        hash.AddValue(Operation);
        hash.AddValue(LineCount);
        hash.AddValue(StartLine);
        hash.AddValue(Select);
        hash.AddValue(Where);
        hash.AddValue(OrderBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
