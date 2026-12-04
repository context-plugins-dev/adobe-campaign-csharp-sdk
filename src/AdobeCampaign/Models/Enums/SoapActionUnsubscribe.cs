using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionUnsubscribe>))]
public sealed class SoapActionUnsubscribe : OpenStringEnum<SoapActionUnsubscribe>
{
    private SoapActionUnsubscribe(string value) : base(value)
    {
    }

    public static readonly SoapActionUnsubscribe NmsSubscriptionUnsubscribe = new("nms:subscription#Unsubscribe");

    public TResult Match<TResult>(Func<TResult> onNmsSubscriptionUnsubscribe, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NmsSubscriptionUnsubscribe => onNmsSubscriptionUnsubscribe(),
            _ => otherwise(Value)
        };

    public void Match(Action onNmsSubscriptionUnsubscribe, Action<string> otherwise)
    {
        if (this == NmsSubscriptionUnsubscribe) onNmsSubscriptionUnsubscribe();
        else otherwise(Value);
    }
}
