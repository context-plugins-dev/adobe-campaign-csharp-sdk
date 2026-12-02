using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Core.Validation;
using AdobeCampaign.Core.Validation.Attributes;
using AdobeCampaign.Models.Enums;

namespace AdobeCampaign.Models;

public record TransactionalEvent
{
    /// <summary>
    /// Recipient email address (for email channel).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// Recipient mobile phone (for SMS channel).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// Push platform (Apple or Google).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pushPlatform")]
    public PushPlatform? PushPlatform { get; init; }

    /// <summary>
    /// Context data for message personalization. Contains dynamic fields matching the transactional message template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ctx")]
    public object? Ctx { get; init; }

    /// <summary>
    /// Optional scheduled send time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled")]
    public DateTimeOffset? Scheduled { get; init; }

    /// <summary>
    /// Optional event expiration time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiration")]
    public DateTimeOffset? Expiration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
