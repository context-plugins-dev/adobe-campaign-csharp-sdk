using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionAdobeCampaignClassicSubscriptionApi>))]
public sealed record SoapActionAdobeCampaignClassicSubscriptionApi : OpenStringEnum<SoapActionAdobeCampaignClassicSubscriptionApi>
{
    private SoapActionAdobeCampaignClassicSubscriptionApi(string value) : base(value)
    {
    }

    public static readonly SoapActionAdobeCampaignClassicSubscriptionApi NmsSubscriptionSubscribe = new(
        "nms:subscription#Subscribe");

    public TResult Match<TResult>(Func<TResult> onNmsSubscriptionSubscribe, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NmsSubscriptionSubscribe => onNmsSubscriptionSubscribe(),
            _ => otherwise(Value)
        };

    public void Match(Action onNmsSubscriptionSubscribe, Action<string> otherwise)
    {
        if (this == NmsSubscriptionSubscribe) onNmsSubscriptionSubscribe();
        else otherwise(Value);
    }
}
