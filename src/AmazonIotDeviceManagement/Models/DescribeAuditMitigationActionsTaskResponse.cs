using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DescribeAuditMitigationActionsTaskResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatus")]
    public AuditMitigationActionsTaskStatusDescribeAuditMitigationActionsTaskResponse? TaskStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatistics")]
    public TaskStatisticsDescribeAuditMitigationActionsTaskResponse? TaskStatistics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public Target? Target { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditCheckToActionsMapping")]
    public AuditCheckToActionsMapping? AuditCheckToActionsMapping { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsDefinition")]
    public IReadOnlyList<MitigationAction>? ActionsDefinition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAuditMitigationActionsTaskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskStatus.ValueEquals(other.TaskStatus)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && TaskStatistics.ValueEquals(other.TaskStatistics)
            && Target.ValueEquals(other.Target)
            && AuditCheckToActionsMapping.ValueEquals(other.AuditCheckToActionsMapping)
            && ActionsDefinition.ValueEquals(other.ActionsDefinition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskStatus);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(TaskStatistics);
        hash.AddValue(Target);
        hash.AddValue(AuditCheckToActionsMapping);
        hash.AddValue(ActionsDefinition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
