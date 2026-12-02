using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// Push platform (Apple or Google).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PushPlatform>))]
public sealed record PushPlatform : OpenStringEnum<PushPlatform>
{
    private PushPlatform(string value) : base(value)
    {
    }

    public static readonly PushPlatform Apns = new("apns");

    public static readonly PushPlatform Gcm = new("gcm");

    public TResult Match<TResult>(Func<TResult> onApns, Func<TResult> onGcm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Apns => onApns(),
            _ when this == Gcm => onGcm(),
            _ => otherwise(Value)
        };

    public void Match(Action onApns, Action onGcm, Action<string> otherwise)
    {
        if (this == Apns) onApns();
        else if (this == Gcm) onGcm();
        else otherwise(Value);
    }
}
