using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ThingGroupsRequestUpdateThingGroup
{
    /// <summary>
    /// Thing group properties.
    /// </summary>
    [JsonPropertyName("thingGroupProperties")]
    public required ThingGroupProperties ThingGroupProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected version of the thing group. If this does not match the version of the thing group being updated, the update will fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedVersion")]
    public int? ExpectedVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
