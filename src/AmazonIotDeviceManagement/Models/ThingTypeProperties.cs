using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The ThingTypeProperties contains information about the thing type including: a thing type description, and a list of searchable thing attribute names.
/// </summary>
public record ThingTypeProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeDescription")]
    [MaxLength(2028)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? ThingTypeDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchableAttributes")]
    public IReadOnlyList<string>? SearchableAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingTypeProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingTypeDescription.ValueEquals(other.ThingTypeDescription)
            && SearchableAttributes.ValueEquals(other.SearchableAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingTypeDescription);
        hash.AddValue(SearchableAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
