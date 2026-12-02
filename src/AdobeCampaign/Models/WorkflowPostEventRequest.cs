using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP envelope containing a signal event to post to a workflow, including the workflow ID, signal activity name, and optional XML variables.
/// </summary>
public record WorkflowPostEventRequest
{
    /// <summary>
    /// Internal ID of the target workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowId")]
    public int? WorkflowId { get; init; }

    /// <summary>
    /// Name of the external signal activity in the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activity")]
    public string? Activity { get; init; }

    /// <summary>
    /// XML element containing variable parameters to pass to the workflow transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public object? Variables { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
