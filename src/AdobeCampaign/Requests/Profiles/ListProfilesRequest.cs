namespace AdobeCampaign.Requests.Profiles;

/// <summary>
/// The inputs of the ListProfiles operation.
/// </summary>
public sealed record ListProfilesRequest
{
    /// <summary>
    /// Number of records to return per page. Default is 25.
    /// </summary>
    public int LineCount { get; init; } = 25;

    /// <summary>
    /// Pagination offset from the next node in previous response.
    /// </summary>
    public int? LineStart { get; init; }

    /// <summary>
    /// Sort order. Use field name for ascending, append %20desc for descending (e.g., email%20desc).
    /// </summary>
    public string? Order { get; init; }

    /// <summary>
    /// Force pagination for tables with more than 100,000 records.
    /// </summary>
    public bool ForcePagination { get; init; } = false;

    /// <summary>
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }
}
