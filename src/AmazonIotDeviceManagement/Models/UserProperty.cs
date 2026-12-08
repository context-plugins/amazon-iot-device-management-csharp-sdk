using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// A key-value pair that you define in the header. Both the key and the value are either literal strings or valid &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/iot-substitution-templates.html"&gt;substitution templates&lt;/a&gt;.
/// </summary>
public record UserProperty
{
    [JsonPropertyName("key")]
    [StringLength(1024, MinimumLength = 0)]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("value")]
    [StringLength(1024, MinimumLength = 0)]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
