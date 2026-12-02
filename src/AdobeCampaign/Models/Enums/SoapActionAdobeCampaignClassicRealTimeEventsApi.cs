using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionAdobeCampaignClassicRealTimeEventsApi>))]
public sealed record SoapActionAdobeCampaignClassicRealTimeEventsApi : OpenStringEnum<SoapActionAdobeCampaignClassicRealTimeEventsApi>
{
    private SoapActionAdobeCampaignClassicRealTimeEventsApi(string value) : base(value)
    {
    }

    public static readonly SoapActionAdobeCampaignClassicRealTimeEventsApi NmsRtEventPushEvent = new(
        "nms:rtEvent#PushEvent");

    public TResult Match<TResult>(Func<TResult> onNmsRtEventPushEvent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NmsRtEventPushEvent => onNmsRtEventPushEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onNmsRtEventPushEvent, Action<string> otherwise)
    {
        if (this == NmsRtEventPushEvent) onNmsRtEventPushEvent();
        else otherwise(Value);
    }
}
