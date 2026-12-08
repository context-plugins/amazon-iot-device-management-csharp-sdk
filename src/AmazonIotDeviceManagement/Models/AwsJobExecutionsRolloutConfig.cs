using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Configuration for the rollout of OTA updates.
/// </summary>
public record AwsJobExecutionsRolloutConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumPerMinute")]
    [Minimum(1)]
    [Maximum(1000)]
    public int? MaximumPerMinute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exponentialRate")]
    public ExponentialRateAwsIoTOtaUpdatesApi? ExponentialRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
