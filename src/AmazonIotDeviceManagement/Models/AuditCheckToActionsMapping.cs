using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuditCheckToActionsMapping
{
    [JsonExtensionData]
    public AdditionalProperties<IReadOnlyList<string>> AdditionalProperties { get; init; } = [];
}
