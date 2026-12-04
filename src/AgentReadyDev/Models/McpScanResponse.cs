using System;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Models;

/// <summary>
/// Result of POST /api/v1/scan/mcp.
/// </summary>
public record McpScanResponse
{
    /// <summary>
    /// Full MCP server scan result: the M-series checks plus a weighted mcpScore (0–100). Independent of the site Vercel score.
    /// </summary>
    [JsonPropertyName("scan")]
    public required McpScan Scan
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("shareUrl")]
    public required string ShareUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
