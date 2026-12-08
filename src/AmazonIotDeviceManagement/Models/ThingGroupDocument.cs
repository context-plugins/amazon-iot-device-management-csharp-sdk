using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The thing group search index document.
/// </summary>
public record ThingGroupDocument
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public string? ThingGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupDescription")]
    [MaxLength(2028)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? ThingGroupDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public AttributesModel? Attributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentGroupNames")]
    public IReadOnlyList<string>? ParentGroupNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingGroupName.ValueEquals(other.ThingGroupName)
            && ThingGroupId.ValueEquals(other.ThingGroupId)
            && ThingGroupDescription.ValueEquals(other.ThingGroupDescription)
            && Attributes.ValueEquals(other.Attributes)
            && ParentGroupNames.ValueEquals(other.ParentGroupNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingGroupName);
        hash.AddValue(ThingGroupId);
        hash.AddValue(ThingGroupDescription);
        hash.AddValue(Attributes);
        hash.AddValue(ParentGroupNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
