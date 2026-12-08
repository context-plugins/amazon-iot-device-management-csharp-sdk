using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// An asset property timestamp entry containing the following information.
/// </summary>
public record AssetPropertyTimestamp
{
    [JsonPropertyName("timeInSeconds")]
    public required string TimeInSeconds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offsetInNanos")]
    public string? OffsetInNanos { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
