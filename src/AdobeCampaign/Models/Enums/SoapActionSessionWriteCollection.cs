using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SoapActionSessionWriteCollection>))]
public sealed class SoapActionSessionWriteCollection : OpenStringEnum<SoapActionSessionWriteCollection>
{
    private SoapActionSessionWriteCollection(string value) : base(value)
    {
    }

    public static readonly SoapActionSessionWriteCollection XtkSessionWriteCollection = new(
        "xtk:session#WriteCollection");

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
