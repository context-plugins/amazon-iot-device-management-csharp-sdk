using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record EnableIoTLoggingParamsVariantGknfia
{
    [JsonPropertyName("roleArnForLogging")]
    [StringLength(2048, MinimumLength = 20)]
    public required string RoleArnForLogging
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("logLevel")]
    public required LogLevelEnableIoTLoggingParams LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
