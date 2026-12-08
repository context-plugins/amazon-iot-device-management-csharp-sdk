using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record AuthorizerRequest
{
    /// <summary>
    /// The ARN of the authorizer's Lambda function.
    /// </summary>
    [JsonPropertyName("authorizerFunctionArn")]
    [MaxLength(2048)]
    [RegularExpression("[\\s\\S]*")]
    public required string AuthorizerFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the token key used to extract the token from the HTTP headers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenKeyName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? TokenKeyName { get; init; }

    /// <summary>
    /// The public keys used to verify the digital signature returned by your custom authentication service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenSigningPublicKeys")]
    public IReadOnlyDictionary<string, string>? TokenSigningPublicKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the create authorizer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    /// <summary>
    /// &lt;p&gt;Metadata which can be used to manage the custom authorizer.&lt;/p&gt; &lt;note&gt; &lt;p&gt;For URI Request parameters use format: ...key1=value1&amp;amp;key2=value2...&lt;/p&gt; &lt;p&gt;For the CLI command-line parameter use format: &amp;amp;&amp;amp;tags "key1=value1&amp;amp;key2=value2..."&lt;/p&gt; &lt;p&gt;For the cli-input-json file use format: "tags": "key1=value1&amp;amp;key2=value2..."&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specifies whether IoT validates the token signature in an authorization request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signingDisabled")]
    public bool? SigningDisabled { get; init; }

    /// <summary>
    /// &lt;p&gt;When &lt;code&gt;true&lt;/code&gt;, the result from the authorizer’s Lambda function is cached for clients that use persistent HTTP connections. The results are cached for the time specified by the Lambda function in &lt;code&gt;refreshAfterInSeconds&lt;/code&gt;. This value does not affect authorization of clients that use MQTT connections.&lt;/p&gt; &lt;p&gt;The default value is &lt;code&gt;false&lt;/code&gt;.&lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableCachingForHttp")]
    public bool? EnableCachingForHttp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorizerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizerFunctionArn.ValueEquals(other.AuthorizerFunctionArn)
            && TokenKeyName.ValueEquals(other.TokenKeyName)
            && TokenSigningPublicKeys.ValueEquals(other.TokenSigningPublicKeys)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && SigningDisabled.ValueEquals(other.SigningDisabled)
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
        hash.AddValue(Tags);
        hash.AddValue(SigningDisabled);
        hash.AddValue(EnableCachingForHttp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
