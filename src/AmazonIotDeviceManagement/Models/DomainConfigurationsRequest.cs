using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DomainConfigurationsRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainName")]
    [StringLength(253, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public string? DomainName { get; init; }

    /// <summary>
    /// The ARNs of the certificates that IoT passes to the device during the TLS handshake. Currently you can specify only one certificate ARN. This value is not required for Amazon Web Services-managed domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificateArns")]
    [MinLength(0)]
    [MaxLength(1)]
    public IReadOnlyList<string>? ServerCertificateArns { get; init; }

    /// <summary>
    /// The certificate used to validate the server certificate and prove domain name ownership. This certificate must be signed by a public certificate authority. This value is not required for Amazon Web Services-managed domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationCertificateArn")]
    [StringLength(2048, MinimumLength = 1)]
    [RegularExpression("arn:aws(-cn|-us-gov|-iso-b|-iso)?:acm:[a-z]{2}-(gov-|iso-|isob-)?[a-z]{4,9}-\\d{1}:\\d{12}:certificate/[a-zA-Z0-9/-]+")]
    public string? ValidationCertificateArn { get; init; }

    /// <summary>
    /// An object that specifies the authorization service for a domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfig")]
    public AuthorizerConfig? AuthorizerConfig { get; init; }

    /// <summary>
    /// &lt;p&gt;The type of service delivered by the endpoint.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Amazon Web Services IoT Core currently supports only the &lt;code&gt;DATA&lt;/code&gt; service type.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceType")]
    public ServiceTypeDomainConfigurationsRequest? ServiceType { get; init; }

    /// <summary>
    /// &lt;p&gt;Metadata which can be used to manage the domain configuration.&lt;/p&gt; &lt;note&gt; &lt;p&gt;For URI Request parameters use format: ...key1=value1&amp;amp;key2=value2...&lt;/p&gt; &lt;p&gt;For the CLI command-line parameter use format: &amp;amp;&amp;amp;tags "key1=value1&amp;amp;key2=value2..."&lt;/p&gt; &lt;p&gt;For the cli-input-json file use format: "tags": "key1=value1&amp;amp;key2=value2..."&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainConfigurationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && ServerCertificateArns.ValueEquals(other.ServerCertificateArns)
            && ValidationCertificateArn.ValueEquals(other.ValidationCertificateArn)
            && AuthorizerConfig.ValueEquals(other.AuthorizerConfig)
            && ServiceType.ValueEquals(other.ServiceType)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(ServerCertificateArns);
        hash.AddValue(ValidationCertificateArn);
        hash.AddValue(AuthorizerConfig);
        hash.AddValue(ServiceType);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
