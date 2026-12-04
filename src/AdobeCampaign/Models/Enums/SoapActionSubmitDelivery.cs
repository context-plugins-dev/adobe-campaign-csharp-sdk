using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionSubmitDelivery>))]
public sealed class SoapActionSubmitDelivery : OpenStringEnum<SoapActionSubmitDelivery>
{
    private SoapActionSubmitDelivery(string value) : base(value)
    {
    }

    public static readonly SoapActionSubmitDelivery NmsDeliverySubmitDelivery = new("nms:delivery#SubmitDelivery");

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
