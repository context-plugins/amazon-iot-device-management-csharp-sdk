using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Information about a Device Defender security profile behavior violation.
/// </summary>
public record ViolationEvent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public string? ViolationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    [StringLength(128, MinimumLength = 1)]
    public string? ThingName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? SecurityProfileName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behavior")]
    public BehaviorViolationEvent? Behavior { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricValue")]
    public MetricValueViolationEvent? MetricValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventAdditionalInfo")]
    public ViolationEventAdditionalInfoViolationEvent? ViolationEventAdditionalInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventType")]
    public ViolationEventTypeViolationEvent? ViolationEventType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationState")]
    public VerificationStateViolationEvent? VerificationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationStateDescription")]
    [MaxLength(1000)]
    [RegularExpression("[^\\p{Cntrl}]*")]
    public string? VerificationStateDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventTime")]
    public DateTimeOffset? ViolationEventTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
