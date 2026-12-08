using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DescribeSecurityProfileResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? SecurityProfileName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileArn")]
    public string? SecurityProfileArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileDescription")]
    [MaxLength(1000)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? SecurityProfileDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behaviors")]
    [MaxLength(100)]
    public IReadOnlyList<BehaviorAwsIoTSecurityProfilesApi>? Behaviors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alertTargets")]
    public AlertTargets? AlertTargets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetain")]
    public IReadOnlyList<string>? AdditionalMetricsToRetain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetainV2")]
    public IReadOnlyList<MetricToRetain>? AdditionalMetricsToRetainV2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSecurityProfileResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileName.ValueEquals(other.SecurityProfileName)
            && SecurityProfileArn.ValueEquals(other.SecurityProfileArn)
            && SecurityProfileDescription.ValueEquals(other.SecurityProfileDescription)
            && Behaviors.ValueEquals(other.Behaviors)
            && AlertTargets.ValueEquals(other.AlertTargets)
            && AdditionalMetricsToRetain.ValueEquals(other.AdditionalMetricsToRetain)
            && AdditionalMetricsToRetainV2.ValueEquals(other.AdditionalMetricsToRetainV2)
            && Version.ValueEquals(other.Version)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileName);
        hash.AddValue(SecurityProfileArn);
        hash.AddValue(SecurityProfileDescription);
        hash.AddValue(Behaviors);
        hash.AddValue(AlertTargets);
        hash.AddValue(AdditionalMetricsToRetain);
        hash.AddValue(AdditionalMetricsToRetainV2);
        hash.AddValue(Version);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
