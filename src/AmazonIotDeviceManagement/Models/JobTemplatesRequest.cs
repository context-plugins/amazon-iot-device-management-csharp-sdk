using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record JobTemplatesRequest
{
    /// <summary>
    /// The ARN of the job to use as the basis for the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobArn")]
    public string? JobArn { get; init; }

    /// <summary>
    /// &lt;p&gt;An S3 link to the job document to use in the template. Required if you don't specify a value for &lt;code&gt;document&lt;/code&gt;.&lt;/p&gt; &lt;note&gt; &lt;p&gt;If the job document resides in an S3 bucket, you must use a placeholder link when specifying the document.&lt;/p&gt; &lt;p&gt;The placeholder link is of the following form:&lt;/p&gt; &lt;p&gt; &lt;code&gt;${aws:iot:s3-presigned-url:https://s3.amazonaws.com/&lt;i&gt;bucket&lt;/i&gt;/&lt;i&gt;key&lt;/i&gt;}&lt;/code&gt; &lt;/p&gt; &lt;p&gt;where &lt;i&gt;bucket&lt;/i&gt; is your bucket name and &lt;i&gt;key&lt;/i&gt; is the object in the bucket to which you are linking.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentSource")]
    [StringLength(1350, MinimumLength = 1)]
    public string? DocumentSource { get; init; }

    /// <summary>
    /// The job document. Required if you don't specify a value for &lt;code&gt;documentSource&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    [MaxLength(32768)]
    public string? Document { get; init; }

    /// <summary>
    /// A description of the job document.
    /// </summary>
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public AbortConfigJobTemplatesRequest? AbortConfig { get; init; }

    /// <summary>
    /// Specifies the amount of time each device has to finish its execution of the job. A timer is started when the job execution status is set to &lt;code&gt;IN_PROGRESS&lt;/code&gt;. If the job execution status is not set to another terminal state before the timer expires, it will be automatically set to &lt;code&gt;TIMED_OUT&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfig")]
    public TimeoutConfig? TimeoutConfig { get; init; }

    /// <summary>
    /// Metadata that can be used to manage the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The configuration that determines how many retries are allowed for each failure type for a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRetryConfig")]
    public JobExecutionsRetryConfigJobTemplatesRequest? JobExecutionsRetryConfig { get; init; }

    /// <summary>
    /// Allows you to configure an optional maintenance window for the rollout of a job document to all devices in the target group for a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maintenanceWindows")]
    public IReadOnlyList<MaintenanceWindow>? MaintenanceWindows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobTemplatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && DocumentSource.ValueEquals(other.DocumentSource)
            && Document.ValueEquals(other.Document)
            && Description.ValueEquals(other.Description)
            && PresignedUrlConfig.ValueEquals(other.PresignedUrlConfig)
            && JobExecutionsRolloutConfig.ValueEquals(other.JobExecutionsRolloutConfig)
            && AbortConfig.ValueEquals(other.AbortConfig)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && Tags.ValueEquals(other.Tags)
            && JobExecutionsRetryConfig.ValueEquals(other.JobExecutionsRetryConfig)
            && MaintenanceWindows.ValueEquals(other.MaintenanceWindows)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(DocumentSource);
        hash.AddValue(Document);
        hash.AddValue(Description);
        hash.AddValue(PresignedUrlConfig);
        hash.AddValue(JobExecutionsRolloutConfig);
        hash.AddValue(AbortConfig);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(Tags);
        hash.AddValue(JobExecutionsRetryConfig);
        hash.AddValue(MaintenanceWindows);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
