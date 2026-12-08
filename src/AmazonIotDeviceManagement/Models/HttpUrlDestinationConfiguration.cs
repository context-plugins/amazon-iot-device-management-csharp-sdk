using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// HTTP URL destination configuration used by the topic rule's HTTP action.
/// </summary>
public record HttpUrlDestinationConfiguration
{
    [JsonPropertyName("confirmationUrl")]
    [MaxLength(2000)]
    public required string ConfirmationUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
