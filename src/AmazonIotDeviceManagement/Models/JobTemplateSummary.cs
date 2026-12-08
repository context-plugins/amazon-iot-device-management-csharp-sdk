using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// An object that contains information about the job template.
/// </summary>
public record JobTemplateSummary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateArn")]
    [StringLength(1600, MinimumLength = 1)]
    [RegularExpression("^arn:[!-~]+$")]
    public string? JobTemplateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateId")]
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? JobTemplateId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
