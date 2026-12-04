using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Models;

/// <summary>
/// An NLWeb result object.
/// </summary>
public record AskResult
{
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("site")]
    public required string Site
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Relevance score (BM25).
    /// </summary>
    [JsonPropertyName("score")]
    public required double Score { get; init; }

    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Schema.org JSON-LD for a result.
    /// </summary>
    [JsonPropertyName("schema_object")]
    public required SchemaObject SchemaObject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
