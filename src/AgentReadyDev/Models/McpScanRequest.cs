using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Core.Validation;
using AgentReadyDev.Core.Validation.Attributes;

namespace AgentReadyDev.Models;

/// <summary>
/// Body for POST /api/v1/scan/mcp. A remote http(s) MCP endpoint (Streamable HTTP).
/// </summary>
public record McpScanRequest
{
    [JsonPropertyName("endpoint")]
    [MaxLength(2000)]
    [Format(FormatKind.Uri)]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
