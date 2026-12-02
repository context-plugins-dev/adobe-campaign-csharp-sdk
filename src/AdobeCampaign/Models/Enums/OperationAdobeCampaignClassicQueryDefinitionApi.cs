using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// Query operation type. get returns single record (error if missing), getIfExists returns single or null, select returns multiple records, count returns record count.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationAdobeCampaignClassicQueryDefinitionApi>))]
public sealed record OperationAdobeCampaignClassicQueryDefinitionApi : OpenStringEnum<OperationAdobeCampaignClassicQueryDefinitionApi>
{
    private OperationAdobeCampaignClassicQueryDefinitionApi(string value) : base(value)
    {
    }

    public static readonly OperationAdobeCampaignClassicQueryDefinitionApi Get = new("get");

    public static readonly OperationAdobeCampaignClassicQueryDefinitionApi GetIfExists = new("getIfExists");

    public static readonly OperationAdobeCampaignClassicQueryDefinitionApi Select = new("select");

    public static readonly OperationAdobeCampaignClassicQueryDefinitionApi Count = new("count");

    public TResult Match<TResult>(Func<TResult> onGet,
        Func<TResult> onGetIfExists,
        Func<TResult> onSelect,
        Func<TResult> onCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == GetIfExists => onGetIfExists(),
            _ when this == Select => onSelect(),
            _ when this == Count => onCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet, Action onGetIfExists, Action onSelect, Action onCount, Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == GetIfExists) onGetIfExists();
        else if (this == Select) onSelect();
        else if (this == Count) onCount();
        else otherwise(Value);
    }
}
