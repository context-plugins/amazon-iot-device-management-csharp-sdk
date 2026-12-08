using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The output from the ListCACertificates operation.
/// </summary>
public record ListCaCertificatesResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificates")]
    public IReadOnlyList<CaCertificate>? Certificates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextMarker")]
    [MaxLength(1024)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? NextMarker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCaCertificatesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Certificates.ValueEquals(other.Certificates)
            && NextMarker.ValueEquals(other.NextMarker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Certificates);
        hash.AddValue(NextMarker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
