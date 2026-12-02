using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Core.Validation;
using AdobeCampaign.Core.Validation.Attributes;

namespace AdobeCampaign.Models;

public record MirrorPage
{
    /// <summary>
    /// Link to the mirror page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("href")]
    [Format(FormatKind.Uri)]
    public string? Href { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
