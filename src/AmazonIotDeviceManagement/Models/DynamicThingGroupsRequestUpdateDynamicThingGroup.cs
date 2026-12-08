using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DynamicThingGroupsRequestUpdateDynamicThingGroup
{
    /// <summary>
    /// Thing group properties.
    /// </summary>
    [JsonPropertyName("thingGroupProperties")]
    public required ThingGroupProperties ThingGroupProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected version of the dynamic thing group to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedVersion")]
    public int? ExpectedVersion { get; init; }

    /// <summary>
    /// &lt;p&gt;The dynamic thing group index to update.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Currently one index is supported: &lt;code&gt;AWS_Things&lt;/code&gt;.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The dynamic thing group search query string to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    [MinLength(1)]
    public string? QueryString { get; init; }

    /// <summary>
    /// &lt;p&gt;The dynamic thing group query version to update.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Currently one query version is supported: "2017-09-30". If not specified, the query version defaults to this value.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryVersion")]
    public string? QueryVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
