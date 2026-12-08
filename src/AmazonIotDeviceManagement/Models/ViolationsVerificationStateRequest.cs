using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record ViolationsVerificationStateRequest
{
    /// <summary>
    /// The verification state of the violation.
    /// </summary>
    [JsonPropertyName("verificationState")]
    public required VerificationStateAwsIoTViolationsApi VerificationState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the verification state of the violation (detect alarm).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationStateDescription")]
    [MaxLength(1000)]
    [RegularExpression("[^\\p{Cntrl}]*")]
    public string? VerificationStateDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
