using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionWorkflowPostEvent>))]
public sealed class SoapActionWorkflowPostEvent : OpenStringEnum<SoapActionWorkflowPostEvent>
{
    private SoapActionWorkflowPostEvent(string value) : base(value)
    {
    }

    public static readonly SoapActionWorkflowPostEvent XtkWorkflowPostEvent = new("xtk:workflow#PostEvent");

    public TResult Match<TResult>(Func<TResult> onXtkWorkflowPostEvent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkWorkflowPostEvent => onXtkWorkflowPostEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkWorkflowPostEvent, Action<string> otherwise)
    {
        if (this == XtkWorkflowPostEvent) onXtkWorkflowPostEvent();
        else otherwise(Value);
    }
}
