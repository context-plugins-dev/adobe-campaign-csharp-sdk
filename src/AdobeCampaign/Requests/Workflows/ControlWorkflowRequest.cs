using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.Workflows;

/// <summary>
/// The inputs of the ControlWorkflow operation.
/// </summary>
public sealed record ControlWorkflowRequest
{
    /// <summary>
    /// The ID of the workflow to control.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }

    public required WorkflowCommand Body { get; init; }
}
