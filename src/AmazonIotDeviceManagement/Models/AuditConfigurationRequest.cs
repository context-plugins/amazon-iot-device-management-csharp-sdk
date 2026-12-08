using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuditConfigurationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the role that grants permission to IoT to access information about your devices, policies, certificates, and other items as required when performing an audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    [StringLength(2048, MinimumLength = 20)]
    public string? RoleArn { get; init; }

    /// <summary>
    /// Information about the targets to which audit notifications are sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditNotificationTargetConfigurations")]
    public IReadOnlyDictionary<string, AuditNotificationTarget>? AuditNotificationTargetConfigurations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// &lt;p&gt;Specifies which audit checks are enabled and disabled for this account. Use &lt;code&gt;DescribeAccountAuditConfiguration&lt;/code&gt; to see the list of all checks, including those that are currently enabled.&lt;/p&gt; &lt;p&gt;Some data collection might start immediately when certain checks are enabled. When a check is disabled, any data collected so far in relation to the check is deleted.&lt;/p&gt; &lt;p&gt;You cannot disable a check if it's used by any scheduled audit. You must first delete the check from the scheduled audit or delete the scheduled audit itself.&lt;/p&gt; &lt;p&gt;On the first call to &lt;code&gt;UpdateAccountAuditConfiguration&lt;/code&gt;, this parameter is required and must specify at least one enabled check.&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditCheckConfigurations")]
    public IReadOnlyDictionary<string, AuditCheckConfiguration>? AuditCheckConfigurations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && AuditNotificationTargetConfigurations.ValueEquals(other.AuditNotificationTargetConfigurations)
            && AuditCheckConfigurations.ValueEquals(other.AuditCheckConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(AuditNotificationTargetConfigurations);
        hash.AddValue(AuditCheckConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
