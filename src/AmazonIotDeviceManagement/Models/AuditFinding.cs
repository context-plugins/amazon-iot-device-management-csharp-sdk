using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The findings (results) of the audit.
/// </summary>
public record AuditFinding
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? FindingId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    [StringLength(40, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public string? TaskId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkName")]
    public string? CheckName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingTime")]
    public DateTimeOffset? FindingTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public AuditFindingSeverityAuditFinding? Severity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonCompliantResource")]
    public NonCompliantResourceAuditFinding? NonCompliantResource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedResources")]
    public IReadOnlyList<RelatedResource>? RelatedResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonForNonCompliance")]
    public string? ReasonForNonCompliance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonForNonComplianceCode")]
    public string? ReasonForNonComplianceCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isSuppressed")]
    public bool? IsSuppressed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingId.ValueEquals(other.FindingId)
            && TaskId.ValueEquals(other.TaskId)
            && CheckName.ValueEquals(other.CheckName)
            && TaskStartTime.ValueEquals(other.TaskStartTime)
            && FindingTime.ValueEquals(other.FindingTime)
            && Severity.ValueEquals(other.Severity)
            && NonCompliantResource.ValueEquals(other.NonCompliantResource)
            && RelatedResources.ValueEquals(other.RelatedResources)
            && ReasonForNonCompliance.ValueEquals(other.ReasonForNonCompliance)
            && ReasonForNonComplianceCode.ValueEquals(other.ReasonForNonComplianceCode)
            && IsSuppressed.ValueEquals(other.IsSuppressed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingId);
        hash.AddValue(TaskId);
        hash.AddValue(CheckName);
        hash.AddValue(TaskStartTime);
        hash.AddValue(FindingTime);
        hash.AddValue(Severity);
        hash.AddValue(NonCompliantResource);
        hash.AddValue(RelatedResources);
        hash.AddValue(ReasonForNonCompliance);
        hash.AddValue(ReasonForNonComplianceCode);
        hash.AddValue(IsSuppressed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
