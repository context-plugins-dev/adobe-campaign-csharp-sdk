using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Extensions;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

public record PaginatedResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Content
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public Count? Count { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next")]
    public Next? Next { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaginatedResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && Count.ValueEquals(other.Count)
            && Next.ValueEquals(other.Next)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(Count);
        hash.AddValue(Next);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
