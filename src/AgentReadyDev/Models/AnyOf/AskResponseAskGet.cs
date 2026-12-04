using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Extensions;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Models.AnyOf;

/// <summary>
/// Either an answer or a failure.
/// </summary>
[JsonConverter(typeof(AskResponseAskGetConverter))]
public record AskResponseAskGet
{
    private readonly Optional<AskAnswer> _askAnswerValue;

    private readonly Optional<AskFailure> _askFailureValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AskResponseAskGet(Optional<AskAnswer> askAnswerValue,
        Optional<AskFailure> askFailureValue,
        Optional<UnknownArm> unknownValue)
    {
        _askAnswerValue = askAnswerValue;
        _askFailureValue = askFailureValue;
        _unknownValue = unknownValue;
    }

    public static AskResponseAskGet AskAnswer(AskAnswer value) =>
        new(Optional<AskAnswer>.Some(value), default, default);

    public static AskResponseAskGet AskFailure(AskFailure value) =>
        new(default, Optional<AskFailure>.Some(value), default);

    internal static AskResponseAskGet Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAskAnswer([NotNullWhen(true)] out AskAnswer? value) => _askAnswerValue.TryGetValue(out value);

    public bool TryGetAskFailure([NotNullWhen(true)] out AskFailure? value) => _askFailureValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AskResponseAskGet(AskAnswer value) => AskAnswer(value);

    public static implicit operator AskResponseAskGet(AskFailure value) => AskFailure(value);

    public TResult Match<TResult>(Func<AskAnswer, TResult> onAskAnswer,
        Func<AskFailure, TResult> onAskFailure,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAskAnswer(out var askAnswerValue) => onAskAnswer(askAnswerValue),
            _ when TryGetAskFailure(out var askFailureValue) => onAskFailure(askFailureValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AskResponseAskGet)} holds no value.")
        };

    public void Match(Action<AskAnswer> onAskAnswer, Action<AskFailure> onAskFailure, Action<JsonElement> otherwise)
    {
        if (TryGetAskAnswer(out var askAnswerValue)) onAskAnswer(askAnswerValue);
        else if (TryGetAskFailure(out var askFailureValue)) onAskFailure(askFailureValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AskResponseAskGet)} holds no value.");
    }

    public virtual bool Equals(AskResponseAskGet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAskAnswer(out var value) => other.TryGetAskAnswer(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAskFailure(out var value) => other.TryGetAskFailure(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetAskAnswer(out var askAnswerValue))
        {
            hash.Add(0);
            hash.AddValue(askAnswerValue);
        }
        else if (TryGetAskFailure(out var askFailureValue))
        {
            hash.Add(1);
            hash.AddValue(askFailureValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AskResponseAskGetConverter : JsonConverter<AskResponseAskGet>
{
    public override AskResponseAskGet Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AskAnswer>(root, options, out var askAnswerValue))
        {
            return AskResponseAskGet.AskAnswer(askAnswerValue);
        }
        if (JsonSerializer.TryDeserialize<AskFailure>(root, options, out var askFailureValue))
        {
            return AskResponseAskGet.AskFailure(askFailureValue);
        }
        return AskResponseAskGet.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AskResponseAskGet value, JsonSerializerOptions options)
    {
        if (value.TryGetAskAnswer(out var askAnswerValue))
        {
            JsonSerializer.Serialize(writer, askAnswerValue, options);
        }
        else if (value.TryGetAskFailure(out var askFailureValue))
        {
            JsonSerializer.Serialize(writer, askFailureValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(AskResponseAskGet)} contains no valid value to serialize.");
        }
    }
}
