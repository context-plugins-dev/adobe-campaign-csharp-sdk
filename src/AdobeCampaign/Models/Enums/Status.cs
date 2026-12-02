using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// Current processing status of the event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Pending = new("pending");

    public static readonly Status Processing = new("processing");

    public static readonly Status Paused = new("paused");

    public static readonly Status Processed = new("processed");

    public static readonly Status Ignored = new("ignored");

    public static readonly Status DeliveryFailed = new("deliveryFailed");

    public static readonly Status RoutingFailed = new("routingFailed");

    public static readonly Status TargetingFailed = new("targetingFailed");

    public static readonly Status TooOld = new("tooOld");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onPaused,
        Func<TResult> onProcessed,
        Func<TResult> onIgnored,
        Func<TResult> onDeliveryFailed,
        Func<TResult> onRoutingFailed,
        Func<TResult> onTargetingFailed,
        Func<TResult> onTooOld,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Paused => onPaused(),
            _ when this == Processed => onProcessed(),
            _ when this == Ignored => onIgnored(),
            _ when this == DeliveryFailed => onDeliveryFailed(),
            _ when this == RoutingFailed => onRoutingFailed(),
            _ when this == TargetingFailed => onTargetingFailed(),
            _ when this == TooOld => onTooOld(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onProcessing,
        Action onPaused,
        Action onProcessed,
        Action onIgnored,
        Action onDeliveryFailed,
        Action onRoutingFailed,
        Action onTargetingFailed,
        Action onTooOld,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Paused) onPaused();
        else if (this == Processed) onProcessed();
        else if (this == Ignored) onIgnored();
        else if (this == DeliveryFailed) onDeliveryFailed();
        else if (this == RoutingFailed) onRoutingFailed();
        else if (this == TargetingFailed) onTargetingFailed();
        else if (this == TooOld) onTooOld();
        else otherwise(Value);
    }
}
