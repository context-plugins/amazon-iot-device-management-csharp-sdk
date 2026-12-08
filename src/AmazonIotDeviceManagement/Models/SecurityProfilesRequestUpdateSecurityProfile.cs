using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record SecurityProfilesRequestUpdateSecurityProfile
{
    /// <summary>
    /// A description of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileDescription")]
    [MaxLength(1000)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? SecurityProfileDescription { get; init; }

    /// <summary>
    /// Specifies the behaviors that, when violated by a device (thing), cause an alert.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behaviors")]
    [MaxLength(100)]
    public IReadOnlyList<BehaviorAwsIoTSecurityProfilesApi>? Behaviors { get; init; }

    /// <summary>
    /// Where the alerts are sent. (Alerts are always sent to the console.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alertTargets")]
    public IReadOnlyDictionary<string, AlertTarget>? AlertTargets
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// &lt;p&gt; &lt;i&gt;Please use &lt;a&gt;UpdateSecurityProfileRequest$additionalMetricsToRetainV2&lt;/a&gt; instead.&lt;/i&gt; &lt;/p&gt; &lt;p&gt;A list of metrics whose data is retained (stored). By default, data is retained for any metric used in the profile's &lt;code&gt;behaviors&lt;/code&gt;, but it is also retained for any metric specified here. Can be used with custom metrics; cannot be used with dimensions.&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetain")]
    public IReadOnlyList<string>? AdditionalMetricsToRetain { get; init; }

    /// <summary>
    /// A list of metrics whose data is retained (stored). By default, data is retained for any metric used in the profile's behaviors, but it is also retained for any metric specified here. Can be used with custom metrics; cannot be used with dimensions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetainV2")]
    public IReadOnlyList<MetricToRetain>? AdditionalMetricsToRetainV2 { get; init; }

    /// <summary>
    /// If true, delete all &lt;code&gt;behaviors&lt;/code&gt; defined for this security profile. If any &lt;code&gt;behaviors&lt;/code&gt; are defined in the current invocation, an exception occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteBehaviors")]
    public bool? DeleteBehaviors { get; init; }

    /// <summary>
    /// If true, delete all &lt;code&gt;alertTargets&lt;/code&gt; defined for this security profile. If any &lt;code&gt;alertTargets&lt;/code&gt; are defined in the current invocation, an exception occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteAlertTargets")]
    public bool? DeleteAlertTargets { get; init; }

    /// <summary>
    /// If true, delete all &lt;code&gt;additionalMetricsToRetain&lt;/code&gt; defined for this security profile. If any &lt;code&gt;additionalMetricsToRetain&lt;/code&gt; are defined in the current invocation, an exception occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteAdditionalMetricsToRetain")]
    public bool? DeleteAdditionalMetricsToRetain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityProfilesRequestUpdateSecurityProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileDescription.ValueEquals(other.SecurityProfileDescription)
            && Behaviors.ValueEquals(other.Behaviors)
            && AlertTargets.ValueEquals(other.AlertTargets)
            && AdditionalMetricsToRetain.ValueEquals(other.AdditionalMetricsToRetain)
            && AdditionalMetricsToRetainV2.ValueEquals(other.AdditionalMetricsToRetainV2)
            && DeleteBehaviors.ValueEquals(other.DeleteBehaviors)
            && DeleteAlertTargets.ValueEquals(other.DeleteAlertTargets)
            && DeleteAdditionalMetricsToRetain.ValueEquals(other.DeleteAdditionalMetricsToRetain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileDescription);
        hash.AddValue(Behaviors);
        hash.AddValue(AlertTargets);
        hash.AddValue(AdditionalMetricsToRetain);
        hash.AddValue(AdditionalMetricsToRetainV2);
        hash.AddValue(DeleteBehaviors);
        hash.AddValue(DeleteAlertTargets);
        hash.AddValue(DeleteAdditionalMetricsToRetain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
