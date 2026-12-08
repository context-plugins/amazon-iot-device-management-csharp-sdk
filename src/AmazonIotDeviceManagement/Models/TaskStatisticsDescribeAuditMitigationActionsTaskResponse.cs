using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record TaskStatisticsDescribeAuditMitigationActionsTaskResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalFindingsCount")]
    public int? TotalFindingsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedFindingsCount")]
    public int? FailedFindingsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("succeededFindingsCount")]
    public int? SucceededFindingsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skippedFindingsCount")]
    public int? SkippedFindingsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceledFindingsCount")]
    public int? CanceledFindingsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties<TaskStatisticsForAuditCheck> AdditionalProperties { get; init; } = [];
}
