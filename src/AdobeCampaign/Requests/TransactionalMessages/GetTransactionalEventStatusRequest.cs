namespace AdobeCampaign.Requests.TransactionalMessages;

/// <summary>
/// The inputs of the GetTransactionalEventStatus operation.
/// </summary>
public sealed record GetTransactionalEventStatusRequest
{
    /// <summary>
    /// The transactional API name.
    /// </summary>
    public required string TransactionalApi { get; init; }

    /// <summary>
    /// The unique event type identifier.
    /// </summary>
    public required string EventId { get; init; }

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }
}
