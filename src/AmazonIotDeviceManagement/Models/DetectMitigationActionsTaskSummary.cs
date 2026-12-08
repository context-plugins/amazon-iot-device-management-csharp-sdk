using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The summary of the mitigation action tasks.
/// </summary>
public record DetectMitigationActionsTaskSummary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? TaskId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatus")]
    public DetectMitigationActionsTaskStatusVariantBdmute? TaskStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskEndTime")]
    public DateTimeOffset? TaskEndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public TargetAwsIoTDetectApi? Target { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventOccurrenceRange")]
    public ViolationEventOccurrenceRangeVariantBzxlqd? ViolationEventOccurrenceRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onlyActiveViolationsIncluded")]
    public bool? OnlyActiveViolationsIncluded { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressedAlertsIncluded")]
    public bool? SuppressedAlertsIncluded { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsDefinition")]
    public IReadOnlyList<MitigationAction>? ActionsDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatistics")]
    public TaskStatisticsAwsIoTDetectApi? TaskStatistics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectMitigationActionsTaskSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskId.ValueEquals(other.TaskId)
            && TaskStatus.ValueEquals(other.TaskStatus)
            && TaskStartTime.ValueEquals(other.TaskStartTime)
            && TaskEndTime.ValueEquals(other.TaskEndTime)
            && Target.ValueEquals(other.Target)
            && ViolationEventOccurrenceRange.ValueEquals(other.ViolationEventOccurrenceRange)
            && OnlyActiveViolationsIncluded.ValueEquals(other.OnlyActiveViolationsIncluded)
            && SuppressedAlertsIncluded.ValueEquals(other.SuppressedAlertsIncluded)
            && ActionsDefinition.ValueEquals(other.ActionsDefinition)
            && TaskStatistics.ValueEquals(other.TaskStatistics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskId);
        hash.AddValue(TaskStatus);
        hash.AddValue(TaskStartTime);
        hash.AddValue(TaskEndTime);
        hash.AddValue(Target);
        hash.AddValue(ViolationEventOccurrenceRange);
        hash.AddValue(OnlyActiveViolationsIncluded);
        hash.AddValue(SuppressedAlertsIncluded);
        hash.AddValue(ActionsDefinition);
        hash.AddValue(TaskStatistics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
