using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The rate of increase for a job rollout. This parameter allows you to define an exponential rate increase for a job rollout.
/// </summary>
public record AwsJobExponentialRolloutRate
{
    [JsonPropertyName("baseRatePerMinute")]
    [Minimum(1)]
    [Maximum(1000)]
    public required int BaseRatePerMinute { get; init; }

    [JsonPropertyName("incrementFactor")]
    public required double IncrementFactor { get; init; }

    [JsonPropertyName("rateIncreaseCriteria")]
    public required RateIncreaseCriteriaVariantVenyxp RateIncreaseCriteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
