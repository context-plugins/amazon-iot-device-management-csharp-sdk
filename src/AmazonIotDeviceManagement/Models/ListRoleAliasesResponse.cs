using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ListRoleAliasesResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleAliases")]
    public IReadOnlyList<string>? RoleAliases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextMarker")]
    [MaxLength(1024)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? NextMarker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListRoleAliasesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleAliases.ValueEquals(other.RoleAliases)
            && NextMarker.ValueEquals(other.NextMarker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleAliases);
        hash.AddValue(NextMarker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
