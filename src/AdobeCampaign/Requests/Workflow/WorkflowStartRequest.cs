using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.Workflow;

/// <summary>
/// The inputs of the WorkflowStart operation.
/// </summary>
public sealed record WorkflowStartRequest
{
    public required SoapActionAdobeCampaignClassicWorkflowApi SoapAction { get; init; }
}
