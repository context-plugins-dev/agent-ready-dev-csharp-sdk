using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Extensions;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;

namespace AgentReadyDev.Models.AnyOf;

[JsonConverter(typeof(QueryAskRequestAnyOfConverter))]
public record QueryAskRequestAnyOf
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<Query> _queryValue;

    private readonly Optional<QueryAskRequest> _queryAskRequestValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private QueryAskRequestAnyOf(Optional<string> stringValue,
        Optional<Query> queryValue,
        Optional<QueryAskRequest> queryAskRequestValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _queryValue = queryValue;
        _queryAskRequestValue = queryAskRequestValue;
        _unknownValue = unknownValue;
    }

    public static QueryAskRequestAnyOf String(string value) =>
        new(Optional<string>.Some(value), default, default, default);

    public static QueryAskRequestAnyOf Query(Query value) =>
        new(default, Optional<Query>.Some(value), default, default);

    public static QueryAskRequestAnyOf QueryAskRequest(QueryAskRequest value) =>
        new(default, default, Optional<QueryAskRequest>.Some(value), default);

    internal static QueryAskRequestAnyOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetQuery([NotNullWhen(true)] out Query? value) => _queryValue.TryGetValue(out value);

    public bool TryGetQueryAskRequest([NotNullWhen(true)] out QueryAskRequest? value) =>
        _queryAskRequestValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator QueryAskRequestAnyOf(string value) => String(value);

    public static implicit operator QueryAskRequestAnyOf(Query value) => Query(value);

    public static implicit operator QueryAskRequestAnyOf(QueryAskRequest value) => QueryAskRequest(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<Query, TResult> onQuery,
        Func<QueryAskRequest, TResult> onQueryAskRequest,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetQuery(out var queryValue) => onQuery(queryValue),
            _ when TryGetQueryAskRequest(out var queryAskRequestValue) => onQueryAskRequest(queryAskRequestValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(QueryAskRequestAnyOf)} holds no value.")
        };

    public void Match(Action<string> onString,
        Action<Query> onQuery,
        Action<QueryAskRequest> onQueryAskRequest,
        Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetQuery(out var queryValue)) onQuery(queryValue);
        else if (TryGetQueryAskRequest(out var queryAskRequestValue)) onQueryAskRequest(queryAskRequestValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(QueryAskRequestAnyOf)} holds no value.");
    }

    public virtual bool Equals(QueryAskRequestAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetQuery(out var value) => other.TryGetQuery(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetQueryAskRequest(out var value) => other.TryGetQueryAskRequest(out var otherValue)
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

        if (TryGetString(out var stringValue))
        {
            hash.Add(0);
            hash.AddValue(stringValue);
        }
        else if (TryGetQuery(out var queryValue))
        {
            hash.Add(1);
            hash.AddValue(queryValue);
        }
        else if (TryGetQueryAskRequest(out var queryAskRequestValue))
        {
            hash.Add(2);
            hash.AddValue(queryAskRequestValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class QueryAskRequestAnyOfConverter : JsonConverter<QueryAskRequestAnyOf>
{
    public override QueryAskRequestAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            if (value.HasMinLength(1) && value.HasMaxLength(2000))
            {
                return QueryAskRequestAnyOf.String(value);
            }
        }
        if (JsonSerializer.TryDeserialize<Query>(root, options, out var queryValue))
        {
            return QueryAskRequestAnyOf.Query(queryValue);
        }
        if (JsonSerializer.TryDeserialize<QueryAskRequest>(root, options, out var queryAskRequestValue))
        {
            return QueryAskRequestAnyOf.QueryAskRequest(queryAskRequestValue);
        }
        return QueryAskRequestAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, QueryAskRequestAnyOf value, JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetQuery(out var queryValue))
        {
            JsonSerializer.Serialize(writer, queryValue, options);
        }
        else if (value.TryGetQueryAskRequest(out var queryAskRequestValue))
        {
            JsonSerializer.Serialize(writer, queryAskRequestValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(QueryAskRequestAnyOf)} contains no valid value to serialize.");
        }
    }
}
