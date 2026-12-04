using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Models;

public record PrivacyRequest
{
    /// <summary>
    /// Name identifying the privacy request.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespace name used to identify the data subject (e.g., email, phone).
    /// </summary>
    [JsonPropertyName("namespaceName")]
    public required string NamespaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value used to look up the data subject in the specified namespace (e.g., the email address).
    /// </summary>
    [JsonPropertyName("reconciliationValue")]
    public required string ReconciliationValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The privacy regulation for the request.
    /// </summary>
    [JsonPropertyName("regulation")]
    public required Regulation Regulation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to access or delete the data subject data.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
