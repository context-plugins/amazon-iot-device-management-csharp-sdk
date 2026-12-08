using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The criteria that determine when and how a job abort takes place.
/// </summary>
public record AbortCriteria
{
    [JsonPropertyName("failureType")]
    public required JobExecutionFailureTypeAbortCriteria FailureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("action")]
    public required AbortActionAbortCriteria Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("thresholdPercentage")]
    [Maximum(100.0)]
    public required double ThresholdPercentage { get; init; }

    [JsonPropertyName("minNumberOfExecutedThings")]
    [Minimum(1)]
    public required int MinNumberOfExecutedThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
