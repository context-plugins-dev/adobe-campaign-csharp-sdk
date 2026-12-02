using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.Profiles;

/// <summary>
/// The inputs of the CreateProfile operation.
/// </summary>
public sealed record CreateProfileRequest
{
    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }

    public required ProfileCreate Body { get; init; }
}
