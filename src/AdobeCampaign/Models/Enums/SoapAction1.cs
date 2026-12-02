using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapAction1>))]
public sealed record SoapAction1 : OpenStringEnum<SoapAction1>
{
    private SoapAction1(string value) : base(value)
    {
    }

    public static readonly SoapAction1 XtkSessionWriteCollection = new("xtk:session#WriteCollection");

    public TResult Match<TResult>(Func<TResult> onXtkSessionWriteCollection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XtkSessionWriteCollection => onXtkSessionWriteCollection(),
            _ => otherwise(Value)
        };

    public void Match(Action onXtkSessionWriteCollection, Action<string> otherwise)
    {
        if (this == XtkSessionWriteCollection) onXtkSessionWriteCollection();
        else otherwise(Value);
    }
}
