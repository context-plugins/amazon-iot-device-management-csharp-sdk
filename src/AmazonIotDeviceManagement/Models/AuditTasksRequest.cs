using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuditTasksRequest
{
    /// <summary>
    /// Which checks are performed during the audit. The checks you specify must be enabled for your account or an exception occurs. Use &lt;code&gt;DescribeAccountAuditConfiguration&lt;/code&gt; to see the list of all checks, including those that are enabled or &lt;code&gt;UpdateAccountAuditConfiguration&lt;/code&gt; to select which checks are enabled.
    /// </summary>
    [JsonPropertyName("targetCheckNames")]
    public required IReadOnlyList<string> TargetCheckNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditTasksRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetCheckNames.ValueEquals(other.TargetCheckNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetCheckNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
