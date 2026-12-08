using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The &lt;code&gt;Job&lt;/code&gt; object contains details about a job.
/// </summary>
public record Job
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobArn")]
    public string? JobArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? JobId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSelection")]
    public TargetSelectionJob? TargetSelection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public JobStatusJob? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forceCanceled")]
    public bool? ForceCanceled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonCode")]
    [MaxLength(128)]
    [RegularExpression("[\\p{Upper}\\p{Digit}_]+")]
    public string? ReasonCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Comment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    [MinLength(1)]
    public IReadOnlyList<string>? Targets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("presignedUrlConfig")]
    public PresignedUrlConfigJob? PresignedUrlConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRolloutConfig")]
    public JobExecutionsRolloutConfigJob? JobExecutionsRolloutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("abortConfig")]
    public AbortConfigJob? AbortConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public DateTimeOffset? CompletedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobProcessDetails")]
    public JobProcessDetailsJob? JobProcessDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfig")]
    public TimeoutConfigJob? TimeoutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceId")]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? NamespaceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateArn")]
    [StringLength(1600, MinimumLength = 1)]
    [RegularExpression("^arn:[!-~]+$")]
    public string? JobTemplateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRetryConfig")]
    public JobExecutionsRetryConfigJob? JobExecutionsRetryConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentParameters")]
    public DocumentParameters? DocumentParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isConcurrent")]
    public bool? IsConcurrent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConfig")]
    public SchedulingConfigJob? SchedulingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledJobRollouts")]
    public IReadOnlyList<ScheduledJobRollout>? ScheduledJobRollouts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Job? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && JobId.ValueEquals(other.JobId)
            && TargetSelection.ValueEquals(other.TargetSelection)
            && Status.ValueEquals(other.Status)
            && ForceCanceled.ValueEquals(other.ForceCanceled)
            && ReasonCode.ValueEquals(other.ReasonCode)
            && Comment.ValueEquals(other.Comment)
            && Targets.ValueEquals(other.Targets)
            && Description.ValueEquals(other.Description)
            && PresignedUrlConfig.ValueEquals(other.PresignedUrlConfig)
            && JobExecutionsRolloutConfig.ValueEquals(other.JobExecutionsRolloutConfig)
            && AbortConfig.ValueEquals(other.AbortConfig)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && JobProcessDetails.ValueEquals(other.JobProcessDetails)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && NamespaceId.ValueEquals(other.NamespaceId)
            && JobTemplateArn.ValueEquals(other.JobTemplateArn)
            && JobExecutionsRetryConfig.ValueEquals(other.JobExecutionsRetryConfig)
            && DocumentParameters.ValueEquals(other.DocumentParameters)
            && IsConcurrent.ValueEquals(other.IsConcurrent)
            && SchedulingConfig.ValueEquals(other.SchedulingConfig)
            && ScheduledJobRollouts.ValueEquals(other.ScheduledJobRollouts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(JobId);
        hash.AddValue(TargetSelection);
        hash.AddValue(Status);
        hash.AddValue(ForceCanceled);
        hash.AddValue(ReasonCode);
        hash.AddValue(Comment);
        hash.AddValue(Targets);
        hash.AddValue(Description);
        hash.AddValue(PresignedUrlConfig);
        hash.AddValue(JobExecutionsRolloutConfig);
        hash.AddValue(AbortConfig);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(JobProcessDetails);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(NamespaceId);
        hash.AddValue(JobTemplateArn);
        hash.AddValue(JobExecutionsRetryConfig);
        hash.AddValue(DocumentParameters);
        hash.AddValue(IsConcurrent);
        hash.AddValue(SchedulingConfig);
        hash.AddValue(ScheduledJobRollouts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
