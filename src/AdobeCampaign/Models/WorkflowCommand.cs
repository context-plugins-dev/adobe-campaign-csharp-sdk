using System;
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
    public required Method Method
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
