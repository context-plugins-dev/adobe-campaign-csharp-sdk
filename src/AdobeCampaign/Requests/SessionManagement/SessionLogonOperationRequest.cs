using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.SessionManagement;

/// <summary>
/// The inputs of the SessionLogon operation.
/// </summary>
public sealed record SessionLogonOperationRequest
{
    public required SoapActionAdobeCampaignClassicSessionManagementApi SoapAction { get; init; }
}
