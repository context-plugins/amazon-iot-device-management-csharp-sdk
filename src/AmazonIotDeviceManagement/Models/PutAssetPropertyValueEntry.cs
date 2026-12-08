using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// An asset property value entry containing the following information.
/// </summary>
public record PutAssetPropertyValueEntry
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryId")]
    public string? EntryId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetId")]
    public string? AssetId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyId")]
    public string? PropertyId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyAlias")]
    [MinLength(1)]
    public string? PropertyAlias { get; init; }

    [JsonPropertyName("propertyValues")]
    [MinLength(1)]
    public required IReadOnlyList<AssetPropertyValue> PropertyValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutAssetPropertyValueEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryId.ValueEquals(other.EntryId)
            && AssetId.ValueEquals(other.AssetId)
            && PropertyId.ValueEquals(other.PropertyId)
            && PropertyAlias.ValueEquals(other.PropertyAlias)
            && PropertyValues.ValueEquals(other.PropertyValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryId);
        hash.AddValue(AssetId);
        hash.AddValue(PropertyId);
        hash.AddValue(PropertyAlias);
        hash.AddValue(PropertyValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
