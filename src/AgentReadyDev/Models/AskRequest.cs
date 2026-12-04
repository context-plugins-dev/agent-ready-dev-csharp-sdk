using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Extensions;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Models.AnyOf;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// NLWeb /ask request. The spec shape is <c>{ query: { text } }</c>; the legacy string and <c>{ query: { q } }</c> forms plus a <c>prefer</c> envelope are also accepted.
/// </summary>
public record AskRequest
{
    [JsonPropertyName("query")]
    public required QueryAskRequestAnyOf Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public ModeAskRequest? Mode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streaming")]
    public Streaming? Streaming { get; init; }

    /// <summary>
    /// Optional filter mapping to an Agent Ready corpus type. 'any' (default) searches everything.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("itemType")]
    public ItemType? ItemType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("site")]
    public string? Site { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("query_id")]
    public string? QueryId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prev")]
    public string? Prev { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decontextualized_query")]
    public string? DecontextualizedQuery { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefer")]
    public Prefer? Prefer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("context")]
    public IReadOnlyList<Context>? Context { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Query.ValueEquals(other.Query)
            && Mode.ValueEquals(other.Mode)
            && Streaming.ValueEquals(other.Streaming)
            && ItemType.ValueEquals(other.ItemType)
            && Site.ValueEquals(other.Site)
            && QueryId.ValueEquals(other.QueryId)
            && Prev.ValueEquals(other.Prev)
            && DecontextualizedQuery.ValueEquals(other.DecontextualizedQuery)
            && Prefer.ValueEquals(other.Prefer)
            && Context.ValueEquals(other.Context)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Query);
        hash.AddValue(Mode);
        hash.AddValue(Streaming);
        hash.AddValue(ItemType);
        hash.AddValue(Site);
        hash.AddValue(QueryId);
        hash.AddValue(Prev);
        hash.AddValue(DecontextualizedQuery);
        hash.AddValue(Prefer);
        hash.AddValue(Context);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
