using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;
using AgentReadyDev.Core.Validation.Attributes;

namespace AgentReadyDev.Models;

/// <summary>
/// The website URL to scan.
/// </summary>
public record ApiX402ScanRequest
{
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
