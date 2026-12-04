using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Extensions;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;
using AgentReadyDev.Core.Validation.Attributes;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// Full scan result. Same shape returned for sync, async, and cached reads.
/// </summary>
public record Scan
{
    [JsonPropertyName("id")]
    public required string Id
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

    /// <summary>
    /// Lifecycle state of a scan. Poll until status is 'completed' or 'failed'.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAgentReadyScansApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("completedAt")]
    public required DateTimeOffset? CompletedAt { get; init; }

    [JsonPropertyName("pagesDiscovered")]
    [Minimum(0)]
    public required int PagesDiscovered { get; init; }

    [JsonPropertyName("pagesScanned")]
    [Minimum(0)]
    public required int PagesScanned { get; init; }

    [JsonPropertyName("vercelScore")]
    [Minimum(0)]
    [Maximum(100)]
    public required int VercelScore { get; init; }

    /// <summary>
    /// Coarse rating bucket derived from the Vercel Agent Readability score.
    /// </summary>
    [JsonPropertyName("vercelRating")]
    public required VercelRating VercelRating
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("llmstxtScore")]
    [Minimum(0)]
    [Maximum(100)]
    public required int LlmstxtScore { get; init; }

    /// <summary>
    /// Accessibility / layout-stability sub-score over the homepage WCAG checks (A-series). Null when no accessibility checks ran. Separate from the Vercel score — accessibility is WCAG, not the Vercel Agent Readability Spec.
    /// </summary>
    [JsonPropertyName("accessibilityScore")]
    [Minimum(0)]
    [Maximum(100)]
    public required int? AccessibilityScore { get; init; }

    /// <summary>
    /// Corpus percentile: share of scanned sites this score beats. Null when the corpus is too small to quote.
    /// </summary>
    [JsonPropertyName("percentile")]
    [Minimum(0)]
    [Maximum(100)]
    public required int? Percentile { get; init; }

    /// <summary>
    /// Number of sites the percentile is measured against. Null with percentile.
    /// </summary>
    [JsonPropertyName("corpusTotal")]
    [Minimum(0)]
    public required int? CorpusTotal { get; init; }

    [JsonPropertyName("siteChecks")]
    public required IReadOnlyList<CheckResultAgentReadyScansApi> SiteChecks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("llmstxtChecks")]
    public required IReadOnlyList<CheckResultAgentReadyScansApi> LlmstxtChecks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pageResults")]
    public required IReadOnlyList<PageResult> PageResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Agent-protocol discovery checks (C-series) plus the accessibility checks (A-series). Populated only for surfaces the site exposes; A-checks run whenever the homepage was fetched. Neither family contributes to the Vercel score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolResults")]
    public IReadOnlyList<CheckResultAgentReadyScansApi>? ProtocolResults { get; init; }

    [JsonPropertyName("shareToken")]
    public required string ShareToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Scan? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && RootUrl.ValueEquals(other.RootUrl)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && PagesDiscovered.ValueEquals(other.PagesDiscovered)
            && PagesScanned.ValueEquals(other.PagesScanned)
            && VercelScore.ValueEquals(other.VercelScore)
            && VercelRating.ValueEquals(other.VercelRating)
            && LlmstxtScore.ValueEquals(other.LlmstxtScore)
            && AccessibilityScore.ValueEquals(other.AccessibilityScore)
            && Percentile.ValueEquals(other.Percentile)
            && CorpusTotal.ValueEquals(other.CorpusTotal)
            && SiteChecks.ValueEquals(other.SiteChecks)
            && LlmstxtChecks.ValueEquals(other.LlmstxtChecks)
            && PageResults.ValueEquals(other.PageResults)
            && ProtocolResults.ValueEquals(other.ProtocolResults)
            && ShareToken.ValueEquals(other.ShareToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(RootUrl);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(PagesDiscovered);
        hash.AddValue(PagesScanned);
        hash.AddValue(VercelScore);
        hash.AddValue(VercelRating);
        hash.AddValue(LlmstxtScore);
        hash.AddValue(AccessibilityScore);
        hash.AddValue(Percentile);
        hash.AddValue(CorpusTotal);
        hash.AddValue(SiteChecks);
        hash.AddValue(LlmstxtChecks);
        hash.AddValue(PageResults);
        hash.AddValue(ProtocolResults);
        hash.AddValue(ShareToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
