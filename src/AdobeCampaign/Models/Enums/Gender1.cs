using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Gender1>))]
public sealed record Gender1 : OpenStringEnum<Gender1>
{
    private Gender1(string value) : base(value)
    {
    }

    public static readonly Gender1 Male = new("male");

    public static readonly Gender1 Female = new("female");

    public static readonly Gender1 Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onMale,
        Func<TResult> onFemale,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Male => onMale(),
            _ when this == Female => onFemale(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onMale, Action onFemale, Action onUnknown, Action<string> otherwise)
    {
        if (this == Male) onMale();
        else if (this == Female) onFemale();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
