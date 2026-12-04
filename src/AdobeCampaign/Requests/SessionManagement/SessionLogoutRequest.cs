using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.SessionManagement;

/// <summary>
/// The inputs of the SessionLogout operation.
/// </summary>
public sealed record SessionLogoutRequest
{
    public required SoapActionSessionLogout SoapAction { get; init; }
}
