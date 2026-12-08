using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DetectMitigationactionsTasksRequest
{
    /// <summary>
    /// The target of a mitigation action task.
    /// </summary>
    [JsonPropertyName("target")]
    public required DetectMitigationActionsTaskTarget Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The actions to be performed when a device has unexpected behavior.
    /// </summary>
    [JsonPropertyName("actions")]
    [MinLength(1)]
    [MaxLength(5)]
    public required IReadOnlyList<string> Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the time period of which violation events occurred between.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventOccurrenceRange")]
    public ViolationEventOccurrenceRangeDetectMitigationactionsTasksRequest? ViolationEventOccurrenceRange { get; init; }

    /// <summary>
    /// Specifies to list only active violations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeOnlyActiveViolations")]
    public bool? IncludeOnlyActiveViolations { get; init; }

    /// <summary>
    /// Specifies to include suppressed alerts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeSuppressedAlerts")]
    public bool? IncludeSuppressedAlerts { get; init; }

    /// <summary>
    /// Each mitigation action task must have a unique client request token. If you try to create a new task with the same token as a task that already exists, an exception occurs. If you omit this value, Amazon Web Services SDKs will automatically generate a unique client request.
    /// </summary>
    [JsonPropertyName("clientRequestToken")]
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9-_]+$")]
    public required string ClientRequestToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectMitigationactionsTasksRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Target.ValueEquals(other.Target)
            && Actions.ValueEquals(other.Actions)
            && ViolationEventOccurrenceRange.ValueEquals(other.ViolationEventOccurrenceRange)
            && IncludeOnlyActiveViolations.ValueEquals(other.IncludeOnlyActiveViolations)
            && IncludeSuppressedAlerts.ValueEquals(other.IncludeSuppressedAlerts)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Target);
        hash.AddValue(Actions);
        hash.AddValue(ViolationEventOccurrenceRange);
        hash.AddValue(IncludeOnlyActiveViolations);
        hash.AddValue(IncludeSuppressedAlerts);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
