using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record StartDetectMitigationActionsTaskResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? TaskId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
