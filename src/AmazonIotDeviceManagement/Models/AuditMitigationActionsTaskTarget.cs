using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Used in MitigationActionParams, this information identifies the target findings to which the mitigation actions are applied. Only one entry appears.
/// </summary>
public record AuditMitigationActionsTaskTarget
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditTaskId")]
    [StringLength(40, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public string? AuditTaskId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingIds")]
    [MinLength(1)]
    [MaxLength(25)]
    public IReadOnlyList<string>? FindingIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditCheckToReasonCodeFilter")]
    public AuditCheckToReasonCodeFilter? AuditCheckToReasonCodeFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditMitigationActionsTaskTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuditTaskId.ValueEquals(other.AuditTaskId)
            && FindingIds.ValueEquals(other.FindingIds)
            && AuditCheckToReasonCodeFilter.ValueEquals(other.AuditCheckToReasonCodeFilter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuditTaskId);
        hash.AddValue(FindingIds);
        hash.AddValue(AuditCheckToReasonCodeFilter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
