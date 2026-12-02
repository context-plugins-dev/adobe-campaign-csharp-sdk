namespace AdobeCampaign.Requests.Metadata;

/// <summary>
/// The inputs of the GetResourceMetadata operation.
/// </summary>
public sealed record GetResourceMetadataRequest
{
    /// <summary>
    /// The name of the resource to describe.
    /// </summary>
    public required string ResourceName { get; init; }

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }
}
