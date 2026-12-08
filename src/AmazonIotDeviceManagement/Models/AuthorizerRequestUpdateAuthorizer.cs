using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record AuthorizerRequestUpdateAuthorizer
{
    /// <summary>
    /// The ARN of the authorizer's Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerFunctionArn")]
    [MaxLength(2048)]
    [RegularExpression("[\\s\\S]*")]
    public string? AuthorizerFunctionArn { get; init; }

    /// <summary>
    /// The key used to extract the token from the HTTP headers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenKeyName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? TokenKeyName { get; init; }

    /// <summary>
    /// The public keys used to verify the token signature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenSigningPublicKeys")]
    public IReadOnlyDictionary<string, string>? TokenSigningPublicKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the update authorizer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAuthorizerRequest? Status { get; init; }

    /// <summary>
    /// When &lt;code&gt;true&lt;/code&gt;, the result from the authorizer’s Lambda function is cached for the time specified in &lt;code&gt;refreshAfterInSeconds&lt;/code&gt;. The cached result is used while the device reuses the same HTTP connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableCachingForHttp")]
    public bool? EnableCachingForHttp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorizerRequestUpdateAuthorizer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizerFunctionArn.ValueEquals(other.AuthorizerFunctionArn)
            && TokenKeyName.ValueEquals(other.TokenKeyName)
            && TokenSigningPublicKeys.ValueEquals(other.TokenSigningPublicKeys)
            && Status.ValueEquals(other.Status)
            && EnableCachingForHttp.ValueEquals(other.EnableCachingForHttp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizerFunctionArn);
        hash.AddValue(TokenKeyName);
        hash.AddValue(TokenSigningPublicKeys);
        hash.AddValue(Status);
        hash.AddValue(EnableCachingForHttp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
