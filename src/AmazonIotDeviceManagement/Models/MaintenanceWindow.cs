using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// An optional configuration within the &lt;code&gt;SchedulingConfig&lt;/code&gt; to setup a recurring maintenance window with a predetermined start time and duration for the rollout of a job document to all devices in a target group for a job.
/// </summary>
public record MaintenanceWindow
{
    [JsonPropertyName("startTime")]
    [StringLength(256, MinimumLength = 1)]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("durationInMinutes")]
    [Minimum(30)]
    [Maximum(1430)]
    public required int DurationInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
