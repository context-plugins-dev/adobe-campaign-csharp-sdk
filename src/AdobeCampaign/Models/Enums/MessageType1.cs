using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MessageType1>))]
public sealed record MessageType1 : OpenStringEnum<MessageType1>
{
    private MessageType1(string value) : base(value)
    {
    }

    public static readonly MessageType1 Email = new("email");

    public static readonly MessageType1 Sms = new("sms");

    public static readonly MessageType1 Push = new("push");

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
