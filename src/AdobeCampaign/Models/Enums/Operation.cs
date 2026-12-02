using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Enum;

namespace AdobeCampaign.Models.Enums;

/// <summary>
/// The write operation to perform. insert creates a new record, insertOrUpdate creates or updates, update modifies existing, delete removes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operation>))]
public sealed record Operation : OpenStringEnum<Operation>
{
    private Operation(string value) : base(value)
    {
    }

    public static readonly Operation Insert = new("insert");

    public static readonly Operation InsertOrUpdate = new("insertOrUpdate");

    public static readonly Operation Update = new("update");

    public static readonly Operation Delete = new("delete");

    public TResult Match<TResult>(Func<TResult> onInsert,
        Func<TResult> onInsertOrUpdate,
        Func<TResult> onUpdate,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insert => onInsert(),
            _ when this == InsertOrUpdate => onInsertOrUpdate(),
            _ when this == Update => onUpdate(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsert,
        Action onInsertOrUpdate,
        Action onUpdate,
        Action onDelete,
        Action<string> otherwise)
    {
        if (this == Insert) onInsert();
        else if (this == InsertOrUpdate) onInsertOrUpdate();
        else if (this == Update) onUpdate();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
