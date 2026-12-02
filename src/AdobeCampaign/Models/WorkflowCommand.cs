using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Models;

public record WorkflowCommand
{
    /// <summary>
    /// The workflow control command to execute.
    /// </summary>
    [JsonPropertyName("method")]
    public required Method Method { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
