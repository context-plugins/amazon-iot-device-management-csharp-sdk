using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record V2LoggingLevelRequest
{
    /// <summary>
    /// A log target.
    /// </summary>
    [JsonPropertyName("logTarget")]
    public required LogTargetV2LoggingLevelRequest LogTarget
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The log level.
    /// </summary>
    [JsonPropertyName("logLevel")]
    public required LogLevelV2LoggingLevelRequest LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
