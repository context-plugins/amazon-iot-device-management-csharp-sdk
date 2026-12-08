using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The thing indexing configuration. For more information, see &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/managing-index.html"&gt;Managing Thing Indexing&lt;/a&gt;.
/// </summary>
public record ThingIndexingConfigurationIndexingConfigRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingIndexingMode")]
    public ThingIndexingModeThingIndexingConfiguration? ThingIndexingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingConnectivityIndexingMode")]
    public ThingConnectivityIndexingModeThingIndexingConfiguration? ThingConnectivityIndexingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceDefenderIndexingMode")]
    public DeviceDefenderIndexingModeThingIndexingConfiguration? DeviceDefenderIndexingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namedShadowIndexingMode")]
    public NamedShadowIndexingModeThingIndexingConfiguration? NamedShadowIndexingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedFields")]
    public IReadOnlyList<Field>? ManagedFields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyList<Field>? CustomFields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public Filter? Filter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingIndexingConfigurationIndexingConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingIndexingMode.ValueEquals(other.ThingIndexingMode)
            && ThingConnectivityIndexingMode.ValueEquals(other.ThingConnectivityIndexingMode)
            && DeviceDefenderIndexingMode.ValueEquals(other.DeviceDefenderIndexingMode)
            && NamedShadowIndexingMode.ValueEquals(other.NamedShadowIndexingMode)
            && ManagedFields.ValueEquals(other.ManagedFields)
            && CustomFields.ValueEquals(other.CustomFields)
            && Filter.ValueEquals(other.Filter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingIndexingMode);
        hash.AddValue(ThingConnectivityIndexingMode);
        hash.AddValue(DeviceDefenderIndexingMode);
        hash.AddValue(NamedShadowIndexingMode);
        hash.AddValue(ManagedFields);
        hash.AddValue(CustomFields);
        hash.AddValue(Filter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
