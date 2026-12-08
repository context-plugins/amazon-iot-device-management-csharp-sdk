using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuditCheckToReasonCodeFilter
{
    [JsonExtensionData]
    public AdditionalProperties<IReadOnlyList<string>> AdditionalProperties { get; init; } = [];
}
