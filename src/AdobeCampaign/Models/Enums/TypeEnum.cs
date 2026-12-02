using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// Whether to access or delete the data subject data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Access = new("access");

    public static readonly TypeEnum Delete = new("delete");

    public TResult Match<TResult>(Func<TResult> onAccess, Func<TResult> onDelete, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Access => onAccess(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccess, Action onDelete, Action<string> otherwise)
    {
        if (this == Access) onAccess();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
