using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// A set of key/value pairs that are used to manage the resource.
/// </summary>
public record Tag
{
    [JsonPropertyName("Key")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("^([\\p{L}\\p{Z}\\p{N}_.:/=+\\-@]*)$")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    [StringLength(256, MinimumLength = 0)]
    public string? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
