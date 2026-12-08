using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Thing group indexing configuration.
/// </summary>
public record ThingGroupIndexingConfigurationIndexingConfigRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupIndexingMode")]
    public ThingGroupIndexingModeThingGroupIndexingConfiguration? ThingGroupIndexingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedFields")]
    public IReadOnlyList<Field>? ManagedFields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyList<Field>? CustomFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupIndexingConfigurationIndexingConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingGroupIndexingMode.ValueEquals(other.ThingGroupIndexingMode)
            && ManagedFields.ValueEquals(other.ManagedFields)
            && CustomFields.ValueEquals(other.CustomFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingGroupIndexingMode);
        hash.AddValue(ManagedFields);
        hash.AddValue(CustomFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
