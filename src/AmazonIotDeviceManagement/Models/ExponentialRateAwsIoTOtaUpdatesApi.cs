using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Models;

public record ExponentialRateAwsIoTOtaUpdatesApi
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
