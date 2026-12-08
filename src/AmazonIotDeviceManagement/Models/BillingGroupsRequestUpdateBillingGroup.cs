using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record BillingGroupsRequestUpdateBillingGroup
{
    /// <summary>
    /// The properties of a billing group.
    /// </summary>
    [JsonPropertyName("billingGroupProperties")]
    public required BillingGroupProperties BillingGroupProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected version of the billing group. If the version of the billing group does not match the expected version specified in the request, the &lt;code&gt;UpdateBillingGroup&lt;/code&gt; request is rejected with a &lt;code&gt;VersionConflictException&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedVersion")]
    public int? ExpectedVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
