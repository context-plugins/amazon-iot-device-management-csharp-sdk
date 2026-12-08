using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record TestInvokeAuthorizerResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAuthenticated")]
    public bool? IsAuthenticated { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principalId")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9]+")]
    public string? PrincipalId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDocuments")]
    public IReadOnlyList<string>? PolicyDocuments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refreshAfterInSeconds")]
    public int? RefreshAfterInSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectAfterInSeconds")]
    public int? DisconnectAfterInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestInvokeAuthorizerResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsAuthenticated.ValueEquals(other.IsAuthenticated)
            && PrincipalId.ValueEquals(other.PrincipalId)
            && PolicyDocuments.ValueEquals(other.PolicyDocuments)
            && RefreshAfterInSeconds.ValueEquals(other.RefreshAfterInSeconds)
            && DisconnectAfterInSeconds.ValueEquals(other.DisconnectAfterInSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsAuthenticated);
        hash.AddValue(PrincipalId);
        hash.AddValue(PolicyDocuments);
        hash.AddValue(RefreshAfterInSeconds);
        hash.AddValue(DisconnectAfterInSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
