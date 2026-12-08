using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Information about an OTA update.
/// </summary>
public record OtaUpdateInfo
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? OtaUpdateId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateArn")]
    public string? OtaUpdateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    [MinLength(1)]
    public IReadOnlyList<string>? Targets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocols")]
    [MinLength(1)]
    [MaxLength(2)]
    public IReadOnlyList<Protocol>? Protocols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobExecutionsRolloutConfig")]
    public AwsJobExecutionsRolloutConfigOtaUpdateInfo? AwsJobExecutionsRolloutConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsJobPresignedUrlConfig")]
    public AwsJobPresignedUrlConfigOtaUpdateInfo? AwsJobPresignedUrlConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSelection")]
    public TargetSelectionOtaUpdateInfo? TargetSelection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateFiles")]
    [MinLength(1)]
    public IReadOnlyList<OtaUpdateFile>? OtaUpdateFiles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateStatus")]
    public OtaUpdateStatusOtaUpdateInfo? OtaUpdateStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobId")]
    public string? AwsIotJobId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobArn")]
    public string? AwsIotJobArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorInfo")]
    public ErrorInfoOtaUpdateInfo? ErrorInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalParameters")]
    public AdditionalParameters? AdditionalParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OtaUpdateInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OtaUpdateId.ValueEquals(other.OtaUpdateId)
            && OtaUpdateArn.ValueEquals(other.OtaUpdateArn)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && Description.ValueEquals(other.Description)
            && Targets.ValueEquals(other.Targets)
            && Protocols.ValueEquals(other.Protocols)
            && AwsJobExecutionsRolloutConfig.ValueEquals(other.AwsJobExecutionsRolloutConfig)
            && AwsJobPresignedUrlConfig.ValueEquals(other.AwsJobPresignedUrlConfig)
            && TargetSelection.ValueEquals(other.TargetSelection)
            && OtaUpdateFiles.ValueEquals(other.OtaUpdateFiles)
            && OtaUpdateStatus.ValueEquals(other.OtaUpdateStatus)
            && AwsIotJobId.ValueEquals(other.AwsIotJobId)
            && AwsIotJobArn.ValueEquals(other.AwsIotJobArn)
            && ErrorInfo.ValueEquals(other.ErrorInfo)
            && AdditionalParameters.ValueEquals(other.AdditionalParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OtaUpdateId);
        hash.AddValue(OtaUpdateArn);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(Description);
        hash.AddValue(Targets);
        hash.AddValue(Protocols);
        hash.AddValue(AwsJobExecutionsRolloutConfig);
        hash.AddValue(AwsJobPresignedUrlConfig);
        hash.AddValue(TargetSelection);
        hash.AddValue(OtaUpdateFiles);
        hash.AddValue(OtaUpdateStatus);
        hash.AddValue(AwsIotJobId);
        hash.AddValue(AwsIotJobArn);
        hash.AddValue(ErrorInfo);
        hash.AddValue(AdditionalParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
