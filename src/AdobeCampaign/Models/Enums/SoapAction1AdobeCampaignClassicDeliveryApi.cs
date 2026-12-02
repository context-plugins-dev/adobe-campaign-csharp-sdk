using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapAction1AdobeCampaignClassicDeliveryApi>))]
public sealed record SoapAction1AdobeCampaignClassicDeliveryApi : OpenStringEnum<SoapAction1AdobeCampaignClassicDeliveryApi>
{
    private SoapAction1AdobeCampaignClassicDeliveryApi(string value) : base(value)
    {
    }

    public static readonly SoapAction1AdobeCampaignClassicDeliveryApi NmsDeliverySubmitDelivery = new(
        "nms:delivery#SubmitDelivery");

    public TResult Match<TResult>(Func<TResult> onNmsDeliverySubmitDelivery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NmsDeliverySubmitDelivery => onNmsDeliverySubmitDelivery(),
            _ => otherwise(Value)
        };

    public void Match(Action onNmsDeliverySubmitDelivery, Action<string> otherwise)
    {
        if (this == NmsDeliverySubmitDelivery) onNmsDeliverySubmitDelivery();
        else otherwise(Value);
    }
}
