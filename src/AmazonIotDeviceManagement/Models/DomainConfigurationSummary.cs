using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// &lt;p&gt;The summary of a domain configuration. A domain configuration specifies custom IoT-specific information about a domain. A domain configuration can be associated with an Amazon Web Services-managed domain (for example, dbc123defghijk.iot.us-west-2.amazonaws.com), a customer managed domain, or a default endpoint.&lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt;Data&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;Jobs&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;CredentialProvider&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt;
/// </summary>
public record DomainConfigurationSummary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w.:-]+")]
    public string? DomainConfigurationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationArn")]
    public string? DomainConfigurationArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceType")]
    public ServiceTypeVariantJfilnd? ServiceType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
