using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapAction1AdobeCampaignClassicRealTimeEventsApi>))]
public sealed record SoapAction1AdobeCampaignClassicRealTimeEventsApi : OpenStringEnum<SoapAction1AdobeCampaignClassicRealTimeEventsApi>
{
    private SoapAction1AdobeCampaignClassicRealTimeEventsApi(string value) : base(value)
    {
    }

    public static readonly SoapAction1AdobeCampaignClassicRealTimeEventsApi NmsBatchEventPushEvents = new(
        "nms:batchEvent#PushEvents");

    public TResult Match<TResult>(Func<TResult> onNmsBatchEventPushEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NmsBatchEventPushEvents => onNmsBatchEventPushEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onNmsBatchEventPushEvents, Action<string> otherwise)
    {
        if (this == NmsBatchEventPushEvents) onNmsBatchEventPushEvents();
        else otherwise(Value);
    }
}
