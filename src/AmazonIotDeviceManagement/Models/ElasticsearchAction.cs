using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// &lt;p&gt;Describes an action that writes data to an Amazon OpenSearch Service domain.&lt;/p&gt; &lt;note&gt; &lt;p&gt;The &lt;code&gt;Elasticsearch&lt;/code&gt; action can only be used by existing rule actions. To create a new rule action or to update an existing rule action, use the &lt;code&gt;OpenSearch&lt;/code&gt; rule action instead. For more information, see &lt;a href="https://docs.aws.amazon.com/iot/latest/apireference/API_OpenSearchAction.html"&gt;OpenSearchAction&lt;/a&gt;.&lt;/p&gt; &lt;/note&gt;
/// </summary>
public record ElasticsearchAction
{
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("endpoint")]
    [RegularExpression("https?://.*")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("index")]
    public required string Index
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
