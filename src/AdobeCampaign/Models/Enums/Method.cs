using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// The workflow control command to execute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Method>))]
public sealed record Method : OpenStringEnum<Method>
{
    private Method(string value) : base(value)
    {
    }

    public static readonly Method Start = new("start");

    public static readonly Method Pause = new("pause");

    public static readonly Method Resume = new("resume");

    public static readonly Method Stop = new("stop");

    public TResult Match<TResult>(Func<TResult> onStart,
        Func<TResult> onPause,
        Func<TResult> onResume,
        Func<TResult> onStop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Start => onStart(),
            _ when this == Pause => onPause(),
            _ when this == Resume => onResume(),
            _ when this == Stop => onStop(),
            _ => otherwise(Value)
        };

    public void Match(Action onStart, Action onPause, Action onResume, Action onStop, Action<string> otherwise)
    {
        if (this == Start) onStart();
        else if (this == Pause) onPause();
        else if (this == Resume) onResume();
        else if (this == Stop) onStop();
        else otherwise(Value);
    }
}
