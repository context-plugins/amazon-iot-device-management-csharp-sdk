using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DescribeScheduledAuditResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frequency")]
    public AuditFrequencyDescribeScheduledAuditResponse? Frequency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayOfMonth")]
    [RegularExpression("^([1-9]|[12][0-9]|3[01])$|^LAST$")]
    public string? DayOfMonth { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayOfWeek")]
    public DayOfWeekDescribeScheduledAuditResponse? DayOfWeek { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetCheckNames")]
    public IReadOnlyList<string>? TargetCheckNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledAuditName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? ScheduledAuditName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledAuditArn")]
    public string? ScheduledAuditArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeScheduledAuditResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Frequency.ValueEquals(other.Frequency)
            && DayOfMonth.ValueEquals(other.DayOfMonth)
            && DayOfWeek.ValueEquals(other.DayOfWeek)
            && TargetCheckNames.ValueEquals(other.TargetCheckNames)
            && ScheduledAuditName.ValueEquals(other.ScheduledAuditName)
            && ScheduledAuditArn.ValueEquals(other.ScheduledAuditArn)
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
        hash.AddValue(ScheduledAuditName);
        hash.AddValue(ScheduledAuditArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
