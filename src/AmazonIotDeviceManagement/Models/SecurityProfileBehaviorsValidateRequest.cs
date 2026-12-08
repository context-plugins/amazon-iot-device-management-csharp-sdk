using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record SecurityProfileBehaviorsValidateRequest
{
    /// <summary>
    /// Specifies the behaviors that, when violated by a device (thing), cause an alert.
    /// </summary>
    [JsonPropertyName("behaviors")]
    [MaxLength(100)]
    public required IReadOnlyList<Behavior> Behaviors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityProfileBehaviorsValidateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Behaviors.ValueEquals(other.Behaviors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Behaviors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
