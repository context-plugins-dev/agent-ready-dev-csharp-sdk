using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Models;

/// <summary>
/// NLWeb failure envelope.
/// </summary>
public record AskFailure
{
    /// <summary>
    /// NLWeb response envelope metadata.
    /// </summary>
    [JsonPropertyName("_meta")]
    public required AskMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("error")]
    public required ErrorWithCodeWithCodeAsCode Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
