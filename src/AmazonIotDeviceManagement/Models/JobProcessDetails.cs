using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The job process details.
/// </summary>
public record JobProcessDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processingTargets")]
    public IReadOnlyList<string>? ProcessingTargets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfCanceledThings")]
    public int? NumberOfCanceledThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSucceededThings")]
    public int? NumberOfSucceededThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfFailedThings")]
    public int? NumberOfFailedThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRejectedThings")]
    public int? NumberOfRejectedThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfQueuedThings")]
    public int? NumberOfQueuedThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfInProgressThings")]
    public int? NumberOfInProgressThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRemovedThings")]
    public int? NumberOfRemovedThings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfTimedOutThings")]
    public int? NumberOfTimedOutThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobProcessDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProcessingTargets.ValueEquals(other.ProcessingTargets)
            && NumberOfCanceledThings.ValueEquals(other.NumberOfCanceledThings)
            && NumberOfSucceededThings.ValueEquals(other.NumberOfSucceededThings)
            && NumberOfFailedThings.ValueEquals(other.NumberOfFailedThings)
            && NumberOfRejectedThings.ValueEquals(other.NumberOfRejectedThings)
            && NumberOfQueuedThings.ValueEquals(other.NumberOfQueuedThings)
            && NumberOfInProgressThings.ValueEquals(other.NumberOfInProgressThings)
            && NumberOfRemovedThings.ValueEquals(other.NumberOfRemovedThings)
            && NumberOfTimedOutThings.ValueEquals(other.NumberOfTimedOutThings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProcessingTargets);
        hash.AddValue(NumberOfCanceledThings);
        hash.AddValue(NumberOfSucceededThings);
        hash.AddValue(NumberOfFailedThings);
        hash.AddValue(NumberOfRejectedThings);
        hash.AddValue(NumberOfQueuedThings);
        hash.AddValue(NumberOfInProgressThings);
        hash.AddValue(NumberOfRemovedThings);
        hash.AddValue(NumberOfTimedOutThings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
