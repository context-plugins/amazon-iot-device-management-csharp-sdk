using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record JobsCancelRequest
{
    /// <summary>
    /// (Optional)A reason code string that explains why the job was canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonCode")]
    [MaxLength(128)]
    [RegularExpression("[\\p{Upper}\\p{Digit}_]+")]
    public string? ReasonCode { get; init; }

    /// <summary>
    /// An optional comment string describing why the job was canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    [MaxLength(2028)]
    [RegularExpression("[^\\p{C}]+")]
    public string? Comment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
