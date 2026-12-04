using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

public record ErrorWithCodeWithCodeAsCode
{
    [JsonPropertyName("code")]
    public required Code Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
