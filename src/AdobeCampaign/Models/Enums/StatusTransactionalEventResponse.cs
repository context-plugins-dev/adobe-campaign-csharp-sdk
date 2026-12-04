using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// Initial status of the event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTransactionalEventResponse>))]
public sealed class StatusTransactionalEventResponse : OpenStringEnum<StatusTransactionalEventResponse>
{
    private StatusTransactionalEventResponse(string value) : base(value)
    {
    }

    public static readonly StatusTransactionalEventResponse Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onPending, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else otherwise(Value);
    }
}
