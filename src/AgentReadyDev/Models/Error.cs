using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Models;

/// <summary>
/// Structured error envelope.
/// </summary>
public record Error
{
    [JsonPropertyName("error")]
    public required ErrorWithCode ErrorValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
