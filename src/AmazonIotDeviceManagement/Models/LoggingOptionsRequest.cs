using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record LoggingOptionsRequest
{
    /// <summary>
    /// Describes the logging options payload.
    /// </summary>
    [JsonPropertyName("loggingOptionsPayload")]
    public required LoggingOptionsPayload LoggingOptionsPayload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
