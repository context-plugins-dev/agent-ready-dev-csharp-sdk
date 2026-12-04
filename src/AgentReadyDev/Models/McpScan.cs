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
/// Full MCP server scan result: the M-series checks plus a weighted mcpScore (0–100). Independent of the site Vercel score.
/// </summary>
public record McpScan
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

    [JsonPropertyName("endpoint")]
    [Format(FormatKind.Uri)]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("host")]
    public required string Host
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusMcpScan Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("mcpScore")]
    [Minimum(0)]
    [Maximum(100)]
    public required int McpScore { get; init; }

    /// <summary>
    /// Coarse rating bucket derived from the Vercel Agent Readability score.
    /// </summary>
    [JsonPropertyName("mcpRating")]
    public required McpRating McpRating
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("serverName")]
    public required string? ServerName { get; init; }

    [JsonPropertyName("serverVersion")]
    public required string? ServerVersion { get; init; }

    [JsonPropertyName("toolCount")]
    public required int? ToolCount { get; init; }

    [JsonPropertyName("resourceCount")]
    public required int? ResourceCount { get; init; }

    [JsonPropertyName("promptCount")]
    public required int? PromptCount { get; init; }

    [JsonPropertyName("checks")]
    public required IReadOnlyList<CheckResult> Checks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(McpScan? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ShareToken.ValueEquals(other.ShareToken)
            && Endpoint.ValueEquals(other.Endpoint)
            && Host.ValueEquals(other.Host)
            && Status.ValueEquals(other.Status)
            && McpScore.ValueEquals(other.McpScore)
            && McpRating.ValueEquals(other.McpRating)
            && ServerName.ValueEquals(other.ServerName)
            && ServerVersion.ValueEquals(other.ServerVersion)
            && ToolCount.ValueEquals(other.ToolCount)
            && ResourceCount.ValueEquals(other.ResourceCount)
            && PromptCount.ValueEquals(other.PromptCount)
            && Checks.ValueEquals(other.Checks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ShareToken);
        hash.AddValue(Endpoint);
        hash.AddValue(Host);
        hash.AddValue(Status);
        hash.AddValue(McpScore);
        hash.AddValue(McpRating);
        hash.AddValue(ServerName);
        hash.AddValue(ServerVersion);
        hash.AddValue(ToolCount);
        hash.AddValue(ResourceCount);
        hash.AddValue(PromptCount);
        hash.AddValue(Checks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
