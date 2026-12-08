using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The configuration that determines how many retries are allowed for each failure type for a job.
/// </summary>
public record JobExecutionsRetryConfig
{
    [JsonPropertyName("criteriaList")]
    [MinLength(1)]
    [MaxLength(2)]
    public required IReadOnlyList<RetryCriteria> CriteriaList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobExecutionsRetryConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CriteriaList.ValueEquals(other.CriteriaList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CriteriaList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
