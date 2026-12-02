namespace AdobeCampaign.Requests.OrganizationalUnits;

/// <summary>
/// The inputs of the ListOrgUnits operation.
/// </summary>
public sealed record ListOrgUnitsRequest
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
    /// Your Adobe Developer Console API Key (Client ID).
    /// </summary>
    public required string XApiKey { get; init; }
}
