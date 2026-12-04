using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionSessionLogout>))]
public sealed class SoapActionSessionLogout : OpenStringEnum<SoapActionSessionLogout>
{
    private SoapActionSessionLogout(string value) : base(value)
    {
    }

    public static readonly SoapActionSessionLogout XtkSessionLogout = new("xtk:session#Logout");

    public TResult Match<TResult>(Func<TResult> onXtkSessionLogout, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkSessionLogout => onXtkSessionLogout(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkSessionLogout, Action<string> otherwise)
    {
        if (this == XtkSessionLogout) onXtkSessionLogout();
        else otherwise(Value);
    }
}
