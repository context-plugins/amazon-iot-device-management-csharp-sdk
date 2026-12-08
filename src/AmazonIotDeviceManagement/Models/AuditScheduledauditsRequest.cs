using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record AuditScheduledauditsRequest
{
    /// <summary>
    /// How often the scheduled audit takes place, either &lt;code&gt;DAILY&lt;/code&gt;, &lt;code&gt;WEEKLY&lt;/code&gt;, &lt;code&gt;BIWEEKLY&lt;/code&gt; or &lt;code&gt;MONTHLY&lt;/code&gt;. The start time of each audit is determined by the system.
    /// </summary>
    [JsonPropertyName("frequency")]
    public required Frequency Frequency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The day of the month on which the scheduled audit takes place. This can be "1" through "31" or "LAST". This field is required if the "frequency" parameter is set to &lt;code&gt;MONTHLY&lt;/code&gt;. If days 29 to 31 are specified, and the month doesn't have that many days, the audit takes place on the &lt;code&gt;LAST&lt;/code&gt; day of the month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayOfMonth")]
    [RegularExpression("^([1-9]|[12][0-9]|3[01])$|^LAST$")]
    public string? DayOfMonth { get; init; }

    /// <summary>
    /// The day of the week on which the scheduled audit takes place, either &lt;code&gt;SUN&lt;/code&gt;, &lt;code&gt;MON&lt;/code&gt;, &lt;code&gt;TUE&lt;/code&gt;, &lt;code&gt;WED&lt;/code&gt;, &lt;code&gt;THU&lt;/code&gt;, &lt;code&gt;FRI&lt;/code&gt;, or &lt;code&gt;SAT&lt;/code&gt;. This field is required if the &lt;code&gt;frequency&lt;/code&gt; parameter is set to &lt;code&gt;WEEKLY&lt;/code&gt; or &lt;code&gt;BIWEEKLY&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayOfWeek")]
    public DayOfWeekAuditScheduledauditsRequest? DayOfWeek { get; init; }

    /// <summary>
    /// Which checks are performed during the scheduled audit. Checks must be enabled for your account. (Use &lt;code&gt;DescribeAccountAuditConfiguration&lt;/code&gt; to see the list of all checks, including those that are enabled or use &lt;code&gt;UpdateAccountAuditConfiguration&lt;/code&gt; to select which checks are enabled.)
    /// </summary>
    [JsonPropertyName("targetCheckNames")]
    public required IReadOnlyList<string> TargetCheckNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metadata that can be used to manage the scheduled audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditScheduledauditsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Frequency.ValueEquals(other.Frequency)
            && DayOfMonth.ValueEquals(other.DayOfMonth)
            && DayOfWeek.ValueEquals(other.DayOfWeek)
            && TargetCheckNames.ValueEquals(other.TargetCheckNames)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Frequency);
        hash.AddValue(DayOfMonth);
        hash.AddValue(DayOfWeek);
        hash.AddValue(TargetCheckNames);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
