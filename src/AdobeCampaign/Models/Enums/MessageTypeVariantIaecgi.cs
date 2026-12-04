using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MessageTypeVariantIaecgi>))]
public sealed class MessageTypeVariantIaecgi : OpenStringEnum<MessageTypeVariantIaecgi>
{
    private MessageTypeVariantIaecgi(string value) : base(value)
    {
    }

    public static readonly MessageTypeVariantIaecgi Email = new("email");

    public static readonly MessageTypeVariantIaecgi Sms = new("sms");

    public static readonly MessageTypeVariantIaecgi Push = new("push");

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
