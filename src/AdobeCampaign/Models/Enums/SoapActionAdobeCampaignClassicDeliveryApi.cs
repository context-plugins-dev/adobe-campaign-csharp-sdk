using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionAdobeCampaignClassicDeliveryApi>))]
public sealed record SoapActionAdobeCampaignClassicDeliveryApi : OpenStringEnum<SoapActionAdobeCampaignClassicDeliveryApi>
{
    private SoapActionAdobeCampaignClassicDeliveryApi(string value) : base(value)
    {
    }

    public static readonly SoapActionAdobeCampaignClassicDeliveryApi NmsDeliveryPrepareAndStart = new(
        "nms:delivery#PrepareAndStart");

    public TResult Match<TResult>(Func<TResult> onNmsDeliveryPrepareAndStart, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NmsDeliveryPrepareAndStart => onNmsDeliveryPrepareAndStart(),
            _ => otherwise(Value)
        };

    public void Match(Action onNmsDeliveryPrepareAndStart, Action<string> otherwise)
    {
        if (this == NmsDeliveryPrepareAndStart) onNmsDeliveryPrepareAndStart();
        else otherwise(Value);
    }
}
