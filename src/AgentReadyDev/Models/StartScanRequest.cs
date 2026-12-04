using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;
using AgentReadyDev.Core.Validation.Attributes;

namespace AgentReadyDev.Models;

/// <summary>
/// Body for POST /api/v1/scans.
/// </summary>
public record StartScanRequest
{
    [JsonPropertyName("url")]
    [MaxLength(2000)]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pageLimit")]
    [Minimum(1)]
    [Maximum(2000)]
    public int? PageLimit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
