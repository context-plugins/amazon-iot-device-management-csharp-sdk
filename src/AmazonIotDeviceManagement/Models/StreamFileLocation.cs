using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Models;

public record StreamFileLocation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? StreamId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileId")]
    [Minimum(0)]
    [Maximum(255)]
    public int? FileId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
