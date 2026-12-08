using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The criteria that determines how many retries are allowed for each failure type for a job.
/// </summary>
public record RetryCriteria
{
    [JsonPropertyName("failureType")]
    public required RetryableFailureTypeRetryCriteria FailureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("numberOfRetries")]
    [Minimum(0)]
    [Maximum(10)]
    public required int NumberOfRetries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
