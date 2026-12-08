using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The authorizer result.
/// </summary>
public record AuthResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authInfo")]
    public AuthInfoAuthResult? AuthInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowed")]
    public AllowedAuthResult? Allowed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("denied")]
    public DeniedAuthResult? Denied { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authDecision")]
    public AuthDecisionAuthResult? AuthDecision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingContextValues")]
    public IReadOnlyList<string>? MissingContextValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthInfo.ValueEquals(other.AuthInfo)
            && Allowed.ValueEquals(other.Allowed)
            && Denied.ValueEquals(other.Denied)
            && AuthDecision.ValueEquals(other.AuthDecision)
            && MissingContextValues.ValueEquals(other.MissingContextValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthInfo);
        hash.AddValue(Allowed);
        hash.AddValue(Denied);
        hash.AddValue(AuthDecision);
        hash.AddValue(MissingContextValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
