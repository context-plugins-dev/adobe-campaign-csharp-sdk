using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapAction1AdobeCampaignClassicWorkflowApi>))]
public sealed record SoapAction1AdobeCampaignClassicWorkflowApi : OpenStringEnum<SoapAction1AdobeCampaignClassicWorkflowApi>
{
    private SoapAction1AdobeCampaignClassicWorkflowApi(string value) : base(value)
    {
    }

    public static readonly SoapAction1AdobeCampaignClassicWorkflowApi XtkWorkflowStop = new("xtk:workflow#Stop");

    public TResult Match<TResult>(Func<TResult> onXtkWorkflowStop, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkWorkflowStop => onXtkWorkflowStop(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkWorkflowStop, Action<string> otherwise)
    {
        if (this == XtkWorkflowStop) onXtkWorkflowStop();
        else otherwise(Value);
    }
}
