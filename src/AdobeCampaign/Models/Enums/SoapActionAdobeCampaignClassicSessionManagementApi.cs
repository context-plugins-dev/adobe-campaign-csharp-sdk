using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionAdobeCampaignClassicSessionManagementApi>))]
public sealed record SoapActionAdobeCampaignClassicSessionManagementApi : OpenStringEnum<SoapActionAdobeCampaignClassicSessionManagementApi>
{
    private SoapActionAdobeCampaignClassicSessionManagementApi(string value) : base(value)
    {
    }

    public static readonly SoapActionAdobeCampaignClassicSessionManagementApi XtkSessionLogon = new(
        "xtk:session#Logon");

    public TResult Match<TResult>(Func<TResult> onXtkSessionLogon, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkSessionLogon => onXtkSessionLogon(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkSessionLogon, Action<string> otherwise)
    {
        if (this == XtkSessionLogon) onXtkSessionLogon();
        else otherwise(Value);
    }
}
