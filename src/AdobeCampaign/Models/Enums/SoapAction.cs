using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapAction>))]
public sealed record SoapAction : OpenStringEnum<SoapAction>
{
    private SoapAction(string value) : base(value)
    {
    }

    public static readonly SoapAction XtkSessionWrite = new("xtk:session#Write");

    public TResult Match<TResult>(Func<TResult> onXtkSessionWrite, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkSessionWrite => onXtkSessionWrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkSessionWrite, Action<string> otherwise)
    {
        if (this == XtkSessionWrite) onXtkSessionWrite();
        else otherwise(Value);
    }
}
