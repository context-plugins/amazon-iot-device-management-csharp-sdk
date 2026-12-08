using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Parameters used when defining a mitigation action that move a set of things to a thing group.
/// </summary>
public record AddThingsToThingGroupParams
{
    [JsonPropertyName("thingGroupNames")]
    [MinLength(1)]
    [MaxLength(10)]
    public required IReadOnlyList<string> ThingGroupNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideDynamicGroups")]
    public bool? OverrideDynamicGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddThingsToThingGroupParams? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingGroupNames.ValueEquals(other.ThingGroupNames)
            && OverrideDynamicGroups.ValueEquals(other.OverrideDynamicGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingGroupNames);
        hash.AddValue(OverrideDynamicGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
