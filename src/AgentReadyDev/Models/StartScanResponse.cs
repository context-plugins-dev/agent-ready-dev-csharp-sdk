using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;
using AgentReadyDev.Core.Validation.Attributes;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// Async-job acknowledgement returned with 202.
/// </summary>
public record StartScanResponse
{
    [JsonPropertyName("id")]
    public required string Id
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

    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pollUrl")]
    public required string PollUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
