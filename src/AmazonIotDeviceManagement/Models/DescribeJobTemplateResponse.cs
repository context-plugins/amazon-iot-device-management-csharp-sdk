using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DescribeJobTemplateResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateArn")]
    [StringLength(1600, MinimumLength = 1)]
    [RegularExpression("^arn:[!-~]+$")]
    public string? JobTemplateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateId")]
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? JobTemplateId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentSource")]
    [StringLength(1350, MinimumLength = 1)]
    public string? DocumentSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    [MaxLength(32768)]
    public string? Document { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Configuration for pre-signed S3 URLs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("presignedUrlConfig")]
    public PresignedUrlConfig? PresignedUrlConfig { get; init; }

    /// <summary>
    /// Allows you to create a staged rollout of a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRolloutConfig")]
    public JobExecutionsRolloutConfig? JobExecutionsRolloutConfig { get; init; }

    /// <summary>
    /// The criteria that determine when and how a job abort takes place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("abortConfig")]
    public AbortConfig? AbortConfig { get; init; }

    /// <summary>
    /// Specifies the amount of time each device has to finish its execution of the job. A timer is started when the job execution status is set to &lt;code&gt;IN_PROGRESS&lt;/code&gt;. If the job execution status is not set to another terminal state before the timer expires, it will be automatically set to &lt;code&gt;TIMED_OUT&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfig")]
    public TimeoutConfig? TimeoutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRetryConfig")]
    public JobExecutionsRetryConfigDescribeJobTemplateResponse? JobExecutionsRetryConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maintenanceWindows")]
    public IReadOnlyList<MaintenanceWindow>? MaintenanceWindows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeJobTemplateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobTemplateArn.ValueEquals(other.JobTemplateArn)
            && JobTemplateId.ValueEquals(other.JobTemplateId)
            && Description.ValueEquals(other.Description)
            && DocumentSource.ValueEquals(other.DocumentSource)
            && Document.ValueEquals(other.Document)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && PresignedUrlConfig.ValueEquals(other.PresignedUrlConfig)
            && JobExecutionsRolloutConfig.ValueEquals(other.JobExecutionsRolloutConfig)
            && AbortConfig.ValueEquals(other.AbortConfig)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && JobExecutionsRetryConfig.ValueEquals(other.JobExecutionsRetryConfig)
            && MaintenanceWindows.ValueEquals(other.MaintenanceWindows)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobTemplateArn);
        hash.AddValue(JobTemplateId);
        hash.AddValue(Description);
        hash.AddValue(DocumentSource);
        hash.AddValue(Document);
        hash.AddValue(CreatedAt);
        hash.AddValue(PresignedUrlConfig);
        hash.AddValue(JobExecutionsRolloutConfig);
        hash.AddValue(AbortConfig);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(JobExecutionsRetryConfig);
        hash.AddValue(MaintenanceWindows);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
