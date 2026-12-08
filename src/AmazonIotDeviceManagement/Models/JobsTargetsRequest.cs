using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record JobsTargetsRequest
{
    /// <summary>
    /// A list of thing group ARNs that define the targets of the job.
    /// </summary>
    [JsonPropertyName("targets")]
    [MinLength(1)]
    public required IReadOnlyList<string> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional comment string describing why the job was associated with the targets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Comment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobsTargetsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Targets.ValueEquals(other.Targets)
            && Comment.ValueEquals(other.Comment)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Targets);
        hash.AddValue(Comment);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
