using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Parameters to define a mitigation action that changes the state of the CA certificate to inactive.
/// </summary>
public record UpdateCaCertificateParams
{
    [JsonPropertyName("action")]
    public required CaCertificateUpdateActionUpdateCaCertificateParams Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
