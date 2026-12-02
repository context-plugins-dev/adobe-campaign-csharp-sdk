using AdobeCampaign.Models;

namespace AdobeCampaign.Requests.TransactionalMessages;

/// <summary>
/// The inputs of the TriggerTransactionalEvent operation.
/// </summary>
public sealed record TriggerTransactionalEventRequest
{
    /// <summary>
    /// The transactional API name corresponding to the event configuration (e.g., EVTorderConfirmation).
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

    public required TransactionalEvent Body { get; init; }
}
