using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Extensions;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

public record Collection
{
    /// <summary>
    /// Target schema name for all entities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("_schema")]
    public string? Schema { get; init; }

    /// <summary>
    /// Array of entity elements to write.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entities")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Entities
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Collection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schema.ValueEquals(other.Schema)
            && Entities.ValueEquals(other.Entities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schema);
        hash.AddValue(Entities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
