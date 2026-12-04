using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Workflow;

/// <summary>
/// The inputs of the WorkflowStop operation.
/// </summary>
public sealed record WorkflowStopRequest
{
    public required SoapActionWorkflowStop SoapAction { get; init; }
}
