using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Requests.DataManagement;

/// <summary>
/// The inputs of the SessionWriteCollection operation.
/// </summary>
public sealed record SessionWriteCollectionRequest
{
    public required SoapAction1 SoapAction { get; init; }
}
