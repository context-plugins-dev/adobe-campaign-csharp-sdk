using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Workflow;

/// <summary>
/// The inputs of the WorkflowPostEvent operation.
/// </summary>
public sealed record WorkflowPostEventOperationRequest
{
    public required SoapActionWorkflowPostEvent SoapAction { get; init; }
}
