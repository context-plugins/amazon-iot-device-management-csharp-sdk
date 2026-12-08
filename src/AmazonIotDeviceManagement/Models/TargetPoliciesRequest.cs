using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record TargetPoliciesRequest
{
    /// <summary>
    /// The &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/security-iam.html"&gt;identity&lt;/a&gt; to which the policy is attached. For example, a thing group or a certificate.
    /// </summary>
    [JsonPropertyName("target")]
    public required string Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
