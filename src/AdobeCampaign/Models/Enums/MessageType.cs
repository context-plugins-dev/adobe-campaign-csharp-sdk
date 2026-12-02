using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// Default channel for the service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageType>))]
public sealed record MessageType : OpenStringEnum<MessageType>
{
    private MessageType(string value) : base(value)
    {
    }

    public static readonly MessageType Email = new("email");

    public static readonly MessageType Sms = new("sms");

    public static readonly MessageType Push = new("push");

    public TResult Match<TResult>(Func<TResult> onEmail,
        Func<TResult> onSms,
        Func<TResult> onPush,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == Sms => onSms(),
            _ when this == Push => onPush(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onSms, Action onPush, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == Sms) onSms();
        else if (this == Push) onPush();
        else otherwise(Value);
    }
}
