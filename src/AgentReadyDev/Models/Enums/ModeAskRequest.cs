using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Enum;

namespace AgentReadyDev.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ModeAskRequest>))]
public sealed class ModeAskRequest : OpenStringEnum<ModeAskRequest>
{
    private ModeAskRequest(string value) : base(value)
    {
    }

    public static readonly ModeAskRequest List = new("list");

    public static readonly ModeAskRequest Summarize = new("summarize");

    public static readonly ModeAskRequest Generate = new("generate");

    public TResult Match<TResult>(Func<TResult> onList,
        Func<TResult> onSummarize,
        Func<TResult> onGenerate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == List => onList(),
            _ when this == Summarize => onSummarize(),
            _ when this == Generate => onGenerate(),
            _ => otherwise(Value)
        };

    public void Match(Action onList, Action onSummarize, Action onGenerate, Action<string> otherwise)
    {
        if (this == List) onList();
        else if (this == Summarize) onSummarize();
        else if (this == Generate) onGenerate();
        else otherwise(Value);
    }
}
