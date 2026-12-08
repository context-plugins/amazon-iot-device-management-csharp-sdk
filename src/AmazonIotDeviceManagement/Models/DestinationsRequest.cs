using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DestinationsRequest
{
    /// <summary>
    /// Configuration of the topic rule destination.
    /// </summary>
    [JsonPropertyName("destinationConfiguration")]
    public required DestinationConfiguration DestinationConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
