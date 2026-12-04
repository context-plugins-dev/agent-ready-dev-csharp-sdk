using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Enum;

namespace AgentReadyDev.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusMcpScan>))]
public sealed class StatusMcpScan : OpenStringEnum<StatusMcpScan>
{
    private StatusMcpScan(string value) : base(value)
    {
    }

    public static readonly StatusMcpScan Completed = new("completed");

    public static readonly StatusMcpScan Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onCompleted, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
