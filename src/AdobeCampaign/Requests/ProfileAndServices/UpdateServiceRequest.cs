using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.ProfileAndServices;

/// <summary>
/// The inputs of the UpdateService operation.
/// </summary>
public sealed record UpdateServiceRequest
{
    /// <summary>
    /// The unique PKEY identifier of the resource.
    /// </summary>
    public required string Pkey { get; init; }

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }

    public required ServiceUpdate Body { get; init; }
}
