using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Structure that contains &lt;code&gt;payloadVersion&lt;/code&gt; and &lt;code&gt;targetArn&lt;/code&gt;.
/// </summary>
public record ProvisioningHook
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadVersion")]
    [StringLength(32, MinimumLength = 10)]
    [RegularExpression("^[0-9-]+$")]
    public string? PayloadVersion { get; init; }

    [JsonPropertyName("targetArn")]
    [MaxLength(2048)]
    public required string TargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
