using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record JobsRequest
{
    /// <summary>
    /// A list of things and thing groups to which the job should be sent.
    /// </summary>
    [JsonPropertyName("targets")]
    [MinLength(1)]
    public required IReadOnlyList<string> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// &lt;p&gt;An S3 link to the job document. Required if you don't specify a value for &lt;code&gt;document&lt;/code&gt;.&lt;/p&gt; &lt;note&gt; &lt;p&gt;If the job document resides in an S3 bucket, you must use a placeholder link when specifying the document.&lt;/p&gt; &lt;p&gt;The placeholder link is of the following form:&lt;/p&gt; &lt;p&gt; &lt;code&gt;${aws:iot:s3-presigned-url:https://s3.amazonaws.com/&lt;i&gt;bucket&lt;/i&gt;/&lt;i&gt;key&lt;/i&gt;}&lt;/code&gt; &lt;/p&gt; &lt;p&gt;where &lt;i&gt;bucket&lt;/i&gt; is your bucket name and &lt;i&gt;key&lt;/i&gt; is the object in the bucket to which you are linking.&lt;/p&gt; &lt;/note&gt;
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
    /// A short text description of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Description { get; init; }

    /// <summary>
    /// Configuration for pre-signed S3 URLs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("presignedUrlConfig")]
    public PresignedUrlConfig? PresignedUrlConfig { get; init; }

    /// <summary>
    /// &lt;p&gt;Specifies whether the job will continue to run (CONTINUOUS), or will be complete after all those things specified as targets have completed the job (SNAPSHOT). If continuous, the job may also be run on a thing when a change is detected in a target. For example, a job will run on a thing when the thing is added to a target group, even after the job was completed by all things originally in the group.&lt;/p&gt; &lt;note&gt; &lt;p&gt;We recommend that you use continuous jobs instead of snapshot jobs for dynamic thing group targets. By using continuous jobs, devices that join the group receive the job execution even after the job has been created.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSelection")]
    public TargetSelectionVariantWqgwha? TargetSelection { get; init; }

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
    public AbortConfigJobsRequest? AbortConfig { get; init; }

    /// <summary>
    /// Specifies the amount of time each device has to finish its execution of the job. A timer is started when the job execution status is set to &lt;code&gt;IN_PROGRESS&lt;/code&gt;. If the job execution status is not set to another terminal state before the timer expires, it will be automatically set to &lt;code&gt;TIMED_OUT&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfig")]
    public TimeoutConfig? TimeoutConfig { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// &lt;p&gt;The namespace used to indicate that a job is a customer-managed job.&lt;/p&gt; &lt;p&gt;When you specify a value for this parameter, Amazon Web Services IoT Core sends jobs notifications to MQTT topics that contain the value in the following format.&lt;/p&gt; &lt;p&gt; &lt;code&gt;$aws/things/&lt;i&gt;THING_NAME&lt;/i&gt;/jobs/&lt;i&gt;JOB_ID&lt;/i&gt;/notify-namespace-&lt;i&gt;NAMESPACE_ID&lt;/i&gt;/&lt;/code&gt; &lt;/p&gt; &lt;note&gt; &lt;p&gt;The &lt;code&gt;namespaceId&lt;/code&gt; feature is in public preview.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceId")]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? NamespaceId { get; init; }

    /// <summary>
    /// The ARN of the job template used to create the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateArn")]
    [StringLength(1600, MinimumLength = 1)]
    [RegularExpression("^arn:[!-~]+$")]
    public string? JobTemplateArn { get; init; }

    /// <summary>
    /// The configuration that determines how many retries are allowed for each failure type for a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExecutionsRetryConfig")]
    public JobExecutionsRetryConfigJobsRequest? JobExecutionsRetryConfig { get; init; }

    /// <summary>
    /// &lt;p&gt;Parameters of an Amazon Web Services managed template that you can specify to create the job document.&lt;/p&gt; &lt;note&gt; &lt;p&gt; &lt;code&gt;documentParameters&lt;/code&gt; can only be used when creating jobs from Amazon Web Services managed templates. This parameter can't be used with custom job templates or to create jobs from them.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentParameters")]
    public IReadOnlyDictionary<string, string>? DocumentParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the date and time that a job will begin the rollout of the job document to all devices in the target group. Additionally, you can specify the end behavior for each job execution when it reaches the scheduled end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConfig")]
    public SchedulingConfig? SchedulingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Targets.ValueEquals(other.Targets)
            && DocumentSource.ValueEquals(other.DocumentSource)
            && Document.ValueEquals(other.Document)
            && Description.ValueEquals(other.Description)
            && PresignedUrlConfig.ValueEquals(other.PresignedUrlConfig)
            && TargetSelection.ValueEquals(other.TargetSelection)
            && JobExecutionsRolloutConfig.ValueEquals(other.JobExecutionsRolloutConfig)
            && AbortConfig.ValueEquals(other.AbortConfig)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && Tags.ValueEquals(other.Tags)
            && NamespaceId.ValueEquals(other.NamespaceId)
            && JobTemplateArn.ValueEquals(other.JobTemplateArn)
            && JobExecutionsRetryConfig.ValueEquals(other.JobExecutionsRetryConfig)
            && DocumentParameters.ValueEquals(other.DocumentParameters)
            && SchedulingConfig.ValueEquals(other.SchedulingConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Targets);
        hash.AddValue(DocumentSource);
        hash.AddValue(Document);
        hash.AddValue(Description);
        hash.AddValue(PresignedUrlConfig);
        hash.AddValue(TargetSelection);
        hash.AddValue(JobExecutionsRolloutConfig);
        hash.AddValue(AbortConfig);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(Tags);
        hash.AddValue(NamespaceId);
        hash.AddValue(JobTemplateArn);
        hash.AddValue(JobExecutionsRetryConfig);
        hash.AddValue(DocumentParameters);
        hash.AddValue(SchedulingConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
