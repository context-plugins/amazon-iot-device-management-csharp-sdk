using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DimensionsRequestUpdateDimension
{
    /// <summary>
    /// Specifies the value or list of values for the dimension. For &lt;code&gt;TOPIC_FILTER&lt;/code&gt; dimensions, this is a pattern used to match the MQTT topic (for example, "admin/#").
    /// </summary>
    [JsonPropertyName("stringValues")]
    [MinLength(1)]
    [MaxLength(100)]
    public required IReadOnlyList<string> StringValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DimensionsRequestUpdateDimension? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StringValues.ValueEquals(other.StringValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StringValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
