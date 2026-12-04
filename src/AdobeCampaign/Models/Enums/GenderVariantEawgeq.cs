using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<GenderVariantEawgeq>))]
public sealed class GenderVariantEawgeq : OpenStringEnum<GenderVariantEawgeq>
{
    private GenderVariantEawgeq(string value) : base(value)
    {
    }

    public static readonly GenderVariantEawgeq Male = new("male");

    public static readonly GenderVariantEawgeq Female = new("female");

    public static readonly GenderVariantEawgeq Unknown = new("unknown");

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
