using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record PoliciesVersionRequest
{
    /// <summary>
    /// The JSON document that describes the policy. Minimum length of 1. Maximum length of 2048, excluding whitespace.
    /// </summary>
    [JsonPropertyName("policyDocument")]
    [StringLength(404600, MinimumLength = 0)]
    [RegularExpression("[\\s\\S]*")]
    public required string PolicyDocument
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
