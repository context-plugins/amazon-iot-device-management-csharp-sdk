using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record OtaUpdatesRequest
{
    /// <summary>
    /// The description of the OTA update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Description { get; init; }

    /// <summary>
    /// The devices targeted to receive OTA updates.
    /// </summary>
    [JsonPropertyName("targets")]
    [MinLength(1)]
    public required IReadOnlyList<string> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol used to transfer the OTA update image. Valid values are [HTTP], [MQTT], [HTTP, MQTT]. When both HTTP and MQTT are specified, the target device can choose the protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocols")]
    [MinLength(1)]
    [MaxLength(2)]
    public IReadOnlyList<Protocol>? Protocols { get; init; }

    /// <summary>
    /// Specifies whether the update will continue to run (CONTINUOUS), or will be complete after all the things specified as targets have completed the update (SNAPSHOT). If continuous, the update may also be run on a thing when a change is detected in a target. For example, an update will run on a thing when the thing is added to a target group, even after the update was completed by all things originally in the group. Valid values: CONTINUOUS | SNAPSHOT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSelection")]
    public TargetSelectionOtaUpdatesRequest? TargetSelection { get; init; }

    /// <summary>
    /// Configuration for the rollout of OTA updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobExecutionsRolloutConfig")]
    public AwsJobExecutionsRolloutConfig? AwsJobExecutionsRolloutConfig { get; init; }

    /// <summary>
    /// Configuration information for pre-signed URLs. Valid when &lt;code&gt;protocols&lt;/code&gt; contains HTTP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobPresignedUrlConfig")]
    public AwsJobPresignedUrlConfig? AwsJobPresignedUrlConfig { get; init; }

    /// <summary>
    /// The criteria that determine when and how a job abort takes place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobAbortConfig")]
    public AwsJobAbortConfig? AwsJobAbortConfig { get; init; }

    /// <summary>
    /// Specifies the amount of time each device has to finish its execution of the job. A timer is started when the job execution status is set to &lt;code&gt;IN_PROGRESS&lt;/code&gt;. If the job execution status is not set to another terminal state before the timer expires, it will be automatically set to &lt;code&gt;TIMED_OUT&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobTimeoutConfig")]
    public AwsJobTimeoutConfig? AwsJobTimeoutConfig { get; init; }

    /// <summary>
    /// The files to be streamed by the OTA update.
    /// </summary>
    [JsonPropertyName("files")]
    [MinLength(1)]
    public required IReadOnlyList<OtaUpdateFile> Files
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM role that grants Amazon Web Services IoT Core access to the Amazon S3, IoT jobs and Amazon Web Services Code Signing resources to create an OTA update job.
    /// </summary>
    [JsonPropertyName("roleArn")]
    [StringLength(2048, MinimumLength = 20)]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of additional OTA update parameters which are name-value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalParameters")]
    public IReadOnlyDictionary<string, string>? AdditionalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Metadata which can be used to manage updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OtaUpdatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && Targets.ValueEquals(other.Targets)
            && Protocols.ValueEquals(other.Protocols)
            && TargetSelection.ValueEquals(other.TargetSelection)
            && AwsJobExecutionsRolloutConfig.ValueEquals(other.AwsJobExecutionsRolloutConfig)
            && AwsJobPresignedUrlConfig.ValueEquals(other.AwsJobPresignedUrlConfig)
            && AwsJobAbortConfig.ValueEquals(other.AwsJobAbortConfig)
            && AwsJobTimeoutConfig.ValueEquals(other.AwsJobTimeoutConfig)
            && Files.ValueEquals(other.Files)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalParameters.ValueEquals(other.AdditionalParameters)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(Targets);
        hash.AddValue(Protocols);
        hash.AddValue(TargetSelection);
        hash.AddValue(AwsJobExecutionsRolloutConfig);
        hash.AddValue(AwsJobPresignedUrlConfig);
        hash.AddValue(AwsJobAbortConfig);
        hash.AddValue(AwsJobTimeoutConfig);
        hash.AddValue(Files);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalParameters);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
