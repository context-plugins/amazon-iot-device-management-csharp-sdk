using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DescribeAuditTaskResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatus")]
    public AuditTaskStatusDescribeAuditTaskResponse? TaskStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskType")]
    public AuditTaskTypeDescribeAuditTaskResponse? TaskType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatistics")]
    public TaskStatisticsDescribeAuditTaskResponse? TaskStatistics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledAuditName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? ScheduledAuditName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditDetails")]
    public AuditDetails? AuditDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
