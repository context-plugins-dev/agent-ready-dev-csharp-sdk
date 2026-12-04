using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Enum;

namespace AgentReadyDev.Models.Enums;

/// <summary>
/// Outcome of a single check.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCheckResult>))]
public sealed class StatusCheckResult : OpenStringEnum<StatusCheckResult>
{
    private StatusCheckResult(string value) : base(value)
    {
    }

    public static readonly StatusCheckResult Pass = new("pass");

    public static readonly StatusCheckResult Fail = new("fail");

    public static readonly StatusCheckResult Warn = new("warn");

    public static readonly StatusCheckResult Error = new("error");

    public TResult Match<TResult>(Func<TResult> onPass,
        Func<TResult> onFail,
        Func<TResult> onWarn,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pass => onPass(),
            _ when this == Fail => onFail(),
            _ when this == Warn => onWarn(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onPass, Action onFail, Action onWarn, Action onError, Action<string> otherwise)
    {
        if (this == Pass) onPass();
        else if (this == Fail) onFail();
        else if (this == Warn) onWarn();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
