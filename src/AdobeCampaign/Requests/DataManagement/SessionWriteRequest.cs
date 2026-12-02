using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.DataManagement;

/// <summary>
/// The inputs of the SessionWrite operation.
/// </summary>
public sealed record SessionWriteRequest
{
    public required SoapAction SoapAction { get; init; }
}
