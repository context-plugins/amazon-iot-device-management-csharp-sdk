using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record TestAuthorizationRequest
{
    /// <summary>
    /// The principal. Valid principals are CertificateArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:cert/&lt;i&gt;certificateId&lt;/i&gt;), thingGroupArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:thinggroup/&lt;i&gt;groupName&lt;/i&gt;) and CognitoId (&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;id&lt;/i&gt;).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principal")]
    public string? Principal { get; init; }

    /// <summary>
    /// The Cognito identity pool ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cognitoIdentityPoolId")]
    public string? CognitoIdentityPoolId { get; init; }

    /// <summary>
    /// A list of authorization info objects. Simulating authorization will create a response for each &lt;code&gt;authInfo&lt;/code&gt; object in the list.
    /// </summary>
    [JsonPropertyName("authInfos")]
    [MinLength(1)]
    [MaxLength(10)]
    public required IReadOnlyList<AuthInfo> AuthInfos
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When testing custom authorization, the policies specified here are treated as if they are attached to the principal being authorized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyNamesToAdd")]
    public IReadOnlyList<string>? PolicyNamesToAdd { get; init; }

    /// <summary>
    /// When testing custom authorization, the policies specified here are treated as if they are not attached to the principal being authorized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyNamesToSkip")]
    public IReadOnlyList<string>? PolicyNamesToSkip { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestAuthorizationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Principal.ValueEquals(other.Principal)
            && CognitoIdentityPoolId.ValueEquals(other.CognitoIdentityPoolId)
            && AuthInfos.ValueEquals(other.AuthInfos)
            && PolicyNamesToAdd.ValueEquals(other.PolicyNamesToAdd)
            && PolicyNamesToSkip.ValueEquals(other.PolicyNamesToSkip)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Principal);
        hash.AddValue(CognitoIdentityPoolId);
        hash.AddValue(AuthInfos);
        hash.AddValue(PolicyNamesToAdd);
        hash.AddValue(PolicyNamesToSkip);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
