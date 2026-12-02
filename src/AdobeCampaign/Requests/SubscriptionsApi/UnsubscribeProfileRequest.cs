namespace AdobeCampaign.Requests.SubscriptionsApi;

/// <summary>
/// The inputs of the UnsubscribeProfile operation.
/// </summary>
public sealed record UnsubscribeProfileRequest
{
    /// <summary>
    /// The PKEY of the service.
    /// </summary>
    public required string ServicePkey { get; init; }

    /// <summary>
    /// The PKEY of the profile to unsubscribe.
    /// </summary>
    public required string ProfilePkey { get; init; }

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }
}
