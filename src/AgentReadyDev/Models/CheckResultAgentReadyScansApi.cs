using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgentReadyDev.Core.Extensions;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Models.Enums;

namespace AgentReadyDev.Models;

/// <summary>
/// Result of a single check.
/// </summary>
public record CheckResultAgentReadyScansApi
{
    [JsonPropertyName("checkId")]
    public required string CheckId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Outcome of a single check.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusCheckResult Status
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

    [JsonPropertyName("howToFix")]
    public required string? HowToFix { get; init; }

    [JsonPropertyName("details")]
    public required IReadOnlyDictionary<string, JsonElement> Details
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CheckResultAgentReadyScansApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CheckId.ValueEquals(other.CheckId)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Message.ValueEquals(other.Message)
            && HowToFix.ValueEquals(other.HowToFix)
            && Details.ValueEquals(other.Details)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CheckId);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Message);
        hash.AddValue(HowToFix);
        hash.AddValue(Details);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
