using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Parameters to define a mitigation action that changes the state of the device certificate to inactive.
/// </summary>
public record UpdateDeviceCertificateParams
{
    [JsonPropertyName("action")]
    public required DeviceCertificateUpdateActionUpdateDeviceCertificateParams Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
