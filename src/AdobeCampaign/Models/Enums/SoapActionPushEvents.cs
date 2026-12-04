using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionPushEvents>))]
public sealed class SoapActionPushEvents : OpenStringEnum<SoapActionPushEvents>
{
    private SoapActionPushEvents(string value) : base(value)
    {
    }

    public static readonly SoapActionPushEvents NmsBatchEventPushEvents = new("nms:batchEvent#PushEvents");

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
