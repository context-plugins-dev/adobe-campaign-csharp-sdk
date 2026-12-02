using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.ProfileAndServices;

/// <summary>
/// The inputs of the CreateService operation.
/// </summary>
public sealed record CreateServiceRequest
{
    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }

    public required ServiceCreate Body { get; init; }
}
