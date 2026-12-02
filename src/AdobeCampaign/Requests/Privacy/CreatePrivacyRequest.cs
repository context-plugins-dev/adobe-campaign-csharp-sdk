using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.Privacy;

/// <summary>
/// The inputs of the CreatePrivacyRequest operation.
/// </summary>
public sealed record CreatePrivacyRequest
{
    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }

    public required PrivacyRequest Body { get; init; }
}
