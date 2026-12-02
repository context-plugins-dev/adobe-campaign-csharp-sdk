using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

/// <summary>
/// SOAP response containing session and security tokens.
/// </summary>
public record SessionLogonResponse
{
    /// <summary>
    /// Session token to be passed as __sessiontoken cookie on subsequent requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionToken")]
    public string? SessionToken { get; init; }

    /// <summary>
    /// Security token to be passed as X-Security-Token header on subsequent requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityToken")]
    public string? SecurityToken { get; init; }

    /// <summary>
    /// Information about the authenticated session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionInfo")]
    public SessionInfo? SessionInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
