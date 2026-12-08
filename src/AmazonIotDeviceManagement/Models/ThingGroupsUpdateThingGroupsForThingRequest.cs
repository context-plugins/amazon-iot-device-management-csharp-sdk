using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ThingGroupsUpdateThingGroupsForThingRequest
{
    /// <summary>
    /// The thing whose group memberships will be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The groups to which the thing will be added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupsToAdd")]
    public IReadOnlyList<string>? ThingGroupsToAdd { get; init; }

    /// <summary>
    /// The groups from which the thing will be removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupsToRemove")]
    public IReadOnlyList<string>? ThingGroupsToRemove { get; init; }

    /// <summary>
    /// Override dynamic thing groups with static thing groups when 10-group limit is reached. If a thing belongs to 10 thing groups, and one or more of those groups are dynamic thing groups, adding a thing to a static group removes the thing from the last dynamic group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideDynamicGroups")]
    public bool? OverrideDynamicGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupsUpdateThingGroupsForThingRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingName.ValueEquals(other.ThingName)
            && ThingGroupsToAdd.ValueEquals(other.ThingGroupsToAdd)
            && ThingGroupsToRemove.ValueEquals(other.ThingGroupsToRemove)
            && OverrideDynamicGroups.ValueEquals(other.OverrideDynamicGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingName);
        hash.AddValue(ThingGroupsToAdd);
        hash.AddValue(ThingGroupsToRemove);
        hash.AddValue(OverrideDynamicGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
