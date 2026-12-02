using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionAdobeCampaignClassicQueryDefinitionApi>))]
public sealed record SoapActionAdobeCampaignClassicQueryDefinitionApi : OpenStringEnum<SoapActionAdobeCampaignClassicQueryDefinitionApi>
{
    private SoapActionAdobeCampaignClassicQueryDefinitionApi(string value) : base(value)
    {
    }

    public static readonly SoapActionAdobeCampaignClassicQueryDefinitionApi XtkQueryDefExecuteQuery = new(
        "xtk:queryDef#ExecuteQuery");

    public TResult Match<TResult>(Func<TResult> onXtkQueryDefExecuteQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkQueryDefExecuteQuery => onXtkQueryDefExecuteQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkQueryDefExecuteQuery, Action<string> otherwise)
    {
        if (this == XtkQueryDefExecuteQuery) onXtkQueryDefExecuteQuery();
        else otherwise(Value);
    }
}
