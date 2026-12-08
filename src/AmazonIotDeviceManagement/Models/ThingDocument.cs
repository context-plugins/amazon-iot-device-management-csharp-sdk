using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The thing search index document.
/// </summary>
public record ThingDocument
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingId")]
    public string? ThingId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingTypeName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupNames")]
    public IReadOnlyList<string>? ThingGroupNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public AttributesModel? Attributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shadow")]
    public string? Shadow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceDefender")]
    public string? DeviceDefender { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivity")]
    public Connectivity? Connectivity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingName.ValueEquals(other.ThingName)
            && ThingId.ValueEquals(other.ThingId)
            && ThingTypeName.ValueEquals(other.ThingTypeName)
            && ThingGroupNames.ValueEquals(other.ThingGroupNames)
            && Attributes.ValueEquals(other.Attributes)
            && Shadow.ValueEquals(other.Shadow)
            && DeviceDefender.ValueEquals(other.DeviceDefender)
            && Connectivity.ValueEquals(other.Connectivity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingName);
        hash.AddValue(ThingId);
        hash.AddValue(ThingTypeName);
        hash.AddValue(ThingGroupNames);
        hash.AddValue(Attributes);
        hash.AddValue(Shadow);
        hash.AddValue(DeviceDefender);
        hash.AddValue(Connectivity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
