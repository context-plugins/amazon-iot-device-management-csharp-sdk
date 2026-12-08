using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The criteria that determine when and how a job abort takes place.
/// </summary>
public record AwsJobAbortCriteria
{
    [JsonPropertyName("failureType")]
    public required AwsJobAbortCriteriaFailureTypeAwsJobAbortCriteria FailureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("action")]
    public required AwsJobAbortCriteriaAbortActionAwsJobAbortCriteria Action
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
