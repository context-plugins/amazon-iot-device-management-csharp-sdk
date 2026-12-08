using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuditCheckConfigurations
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties<AuditCheckConfiguration> AdditionalProperties { get; init; } = [];
}
