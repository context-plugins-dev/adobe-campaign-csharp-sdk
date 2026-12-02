using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// The privacy regulation for the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Regulation>))]
public sealed record Regulation : OpenStringEnum<Regulation>
{
    private Regulation(string value) : base(value)
    {
    }

    public static readonly Regulation Gdpr = new("gdpr");

    public static readonly Regulation Ccpa = new("ccpa");

    public TResult Match<TResult>(Func<TResult> onGdpr, Func<TResult> onCcpa, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gdpr => onGdpr(),
            _ when this == Ccpa => onCcpa(),
            _ => otherwise(Value)
        };

    public void Match(Action onGdpr, Action onCcpa, Action<string> otherwise)
    {
        if (this == Gdpr) onGdpr();
        else if (this == Ccpa) onCcpa();
        else otherwise(Value);
    }
}
