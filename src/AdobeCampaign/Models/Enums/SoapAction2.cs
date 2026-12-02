using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapAction2>))]
public sealed record SoapAction2 : OpenStringEnum<SoapAction2>
{
    private SoapAction2(string value) : base(value)
    {
    }

    public static readonly SoapAction2 XtkWorkflowPostEvent = new("xtk:workflow#PostEvent");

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
