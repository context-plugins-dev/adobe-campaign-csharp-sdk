using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Extensions;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Core.Validation;
using AdobeCampaign.Core.Validation.Attributes;

namespace AdobeCampaign.Models;

public record RtEvent
{
    /// <summary>
    /// Event type name matching the Message Center event configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Recipient email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// Origin identifier for tracking the event source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("origin")]
    public string? Origin { get; init; }

    /// <summary>
    /// Preferred delivery channel. 0 = email, 1 = mobile (SMS), 2 = phone, 3 = push notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wishedChannel")]
    public int? WishedChannel { get; init; }

    /// <summary>
    /// External identifier for deduplication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// Recipient mobile phone number (for SMS channel).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// Optional scheduled processing time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled")]
    public DateTimeOffset? Scheduled { get; init; }

    /// <summary>
    /// Context data XML element containing personalization variables for the transactional message template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ctx")]
    public IReadOnlyDictionary<string, JsonElement>? Ctx
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RtEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Email.ValueEquals(other.Email)
            && Origin.ValueEquals(other.Origin)
            && WishedChannel.ValueEquals(other.WishedChannel)
            && ExternalId.ValueEquals(other.ExternalId)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && Scheduled.ValueEquals(other.Scheduled)
            && Ctx.ValueEquals(other.Ctx)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Email);
        hash.AddValue(Origin);
        hash.AddValue(WishedChannel);
        hash.AddValue(ExternalId);
        hash.AddValue(MobilePhone);
        hash.AddValue(Scheduled);
        hash.AddValue(Ctx);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
