using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// NLWeb response envelope metadata.
/// </summary>
public record AskMeta
{
    [JsonPropertyName("response_type")]
    public required ResponseType ResponseType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("version")]
    public string Version { get; } = "0.55";

    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
