using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;
using AgentReadyDev.Core.Validation.Attributes;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// Lightweight scan listing entry.
/// </summary>
public record ScanSummary
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("shareToken")]
    public required string ShareToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("rootUrl")]
    [Format(FormatKind.Uri)]
    public required string RootUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("vercelScore")]
    public required int? VercelScore { get; init; }

    /// <summary>
    /// Coarse rating bucket derived from the Vercel Agent Readability score.
    /// </summary>
    [JsonPropertyName("vercelRating")]
    public required VercelRating? VercelRating { get; init; }

    [JsonPropertyName("llmstxtScore")]
    public required int? LlmstxtScore { get; init; }

    /// <summary>
    /// Accessibility sub-score (A-series WCAG checks). Null for scans run before the score was persisted.
    /// </summary>
    [JsonPropertyName("accessibilityScore")]
    public required int? AccessibilityScore { get; init; }

    [JsonPropertyName("percentile")]
    [Minimum(0)]
    [Maximum(100)]
    public required int? Percentile { get; init; }

    [JsonPropertyName("corpusTotal")]
    [Minimum(0)]
    public required int? CorpusTotal { get; init; }

    [JsonPropertyName("pagesScanned")]
    public required int? PagesScanned { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
