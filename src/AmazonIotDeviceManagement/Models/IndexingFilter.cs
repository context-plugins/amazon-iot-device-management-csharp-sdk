using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Provides additional filters for specific data sources. Named shadow is the only data source that currently supports and requires a filter. To add named shadows to your fleet indexing configuration, set &lt;code&gt;namedShadowIndexingMode&lt;/code&gt; to be &lt;code&gt;ON&lt;/code&gt; and specify your shadow names in &lt;code&gt;filter&lt;/code&gt;.
/// </summary>
public record IndexingFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namedShadowNames")]
    public IReadOnlyList<string>? NamedShadowNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IndexingFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NamedShadowNames.ValueEquals(other.NamedShadowNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NamedShadowNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
