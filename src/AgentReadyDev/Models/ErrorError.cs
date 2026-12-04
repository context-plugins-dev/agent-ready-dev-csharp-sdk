using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Models;

/// <summary>
/// Structured error envelope.
/// </summary>
public record ErrorError
{
    [JsonPropertyName("error")]
    public required ErrorWithCode Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
