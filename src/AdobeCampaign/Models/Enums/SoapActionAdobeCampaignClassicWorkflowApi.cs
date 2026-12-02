using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionAdobeCampaignClassicWorkflowApi>))]
public sealed record SoapActionAdobeCampaignClassicWorkflowApi : OpenStringEnum<SoapActionAdobeCampaignClassicWorkflowApi>
{
    private SoapActionAdobeCampaignClassicWorkflowApi(string value) : base(value)
    {
    }

    public static readonly SoapActionAdobeCampaignClassicWorkflowApi XtkWorkflowStart = new("xtk:workflow#Start");

    public TResult Match<TResult>(Func<TResult> onXtkWorkflowStart, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkWorkflowStart => onXtkWorkflowStart(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkWorkflowStart, Action<string> otherwise)
    {
        if (this == XtkWorkflowStart) onXtkWorkflowStart();
        else otherwise(Value);
    }
}
