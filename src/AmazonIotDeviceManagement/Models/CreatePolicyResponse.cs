using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The output from the CreatePolicy operation.
/// </summary>
public record CreatePolicyResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w+=,.@-]+")]
    public string? PolicyName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyArn")]
    public string? PolicyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDocument")]
    [StringLength(404600, MinimumLength = 0)]
    [RegularExpression("[\\s\\S]*")]
    public string? PolicyDocument { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyVersionId")]
    [RegularExpression("[0-9]+")]
    public string? PolicyVersionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
