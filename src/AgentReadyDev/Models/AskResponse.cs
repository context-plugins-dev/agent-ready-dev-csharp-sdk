using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Extensions;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// Either an answer or a failure.
/// </summary>
public record AskResponse
{
    /// <summary>
    /// NLWeb response envelope metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("_meta")]
    public AskMeta? Meta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("query_id")]
    public string? QueryId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("site")]
    public string? Site { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public Mode? Mode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("query")]
    public string? Query { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<AskResult>? Results { get; init; }

    /// <summary>
    /// Present when mode is 'summarize'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public ErrorWithCodeWithCodeAsCode? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Meta.ValueEquals(other.Meta)
            && QueryId.ValueEquals(other.QueryId)
            && Site.ValueEquals(other.Site)
            && Mode.ValueEquals(other.Mode)
            && Query.ValueEquals(other.Query)
            && Results.ValueEquals(other.Results)
            && Summary.ValueEquals(other.Summary)
            && Error.ValueEquals(other.Error)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Meta);
        hash.AddValue(QueryId);
        hash.AddValue(Site);
        hash.AddValue(Mode);
        hash.AddValue(Query);
        hash.AddValue(Results);
        hash.AddValue(Summary);
        hash.AddValue(Error);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
