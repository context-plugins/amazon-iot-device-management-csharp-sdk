using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The configuration of an ML Detect Security Profile.
/// </summary>
public record MachineLearningDetectionConfig
{
    [JsonPropertyName("confidenceLevel")]
    public required ConfidenceLevelVariantMtiqnl ConfidenceLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
