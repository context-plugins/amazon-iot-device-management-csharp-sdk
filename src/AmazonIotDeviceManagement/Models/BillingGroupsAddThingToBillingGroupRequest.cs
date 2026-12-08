using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record BillingGroupsAddThingToBillingGroupRequest
{
    /// <summary>
    /// &lt;p&gt;The name of the billing group.&lt;/p&gt; &lt;note&gt; &lt;p&gt;This call is asynchronous. It might take several seconds for the detachment to propagate.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? BillingGroupName { get; init; }

    /// <summary>
    /// The ARN of the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingGroupArn")]
    public string? BillingGroupArn { get; init; }

    /// <summary>
    /// The name of the thing to be added to the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The ARN of the thing to be added to the billing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingArn")]
    public string? ThingArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
