using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Extensions;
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
    public IReadOnlyDictionary<string, JsonElement>? Variables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkflowPostEventRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkflowId.ValueEquals(other.WorkflowId)
            && Activity.ValueEquals(other.Activity)
            && Variables.ValueEquals(other.Variables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkflowId);
        hash.AddValue(Activity);
        hash.AddValue(Variables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
