using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DynamicThingGroupsRequest
{
    /// <summary>
    /// Thing group properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupProperties")]
    public ThingGroupProperties? ThingGroupProperties { get; init; }

    /// <summary>
    /// &lt;p&gt;The dynamic thing group index name.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Currently one index is supported: &lt;code&gt;AWS_Things&lt;/code&gt;.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? IndexName { get; init; }

    /// <summary>
    /// &lt;p&gt;The dynamic thing group search query string.&lt;/p&gt; &lt;p&gt;See &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/query-syntax.html"&gt;Query Syntax&lt;/a&gt; for information about query string syntax.&lt;/p&gt;
    /// </summary>
    [JsonPropertyName("queryString")]
    [MinLength(1)]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// &lt;p&gt;The dynamic thing group query version.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Currently one query version is supported: "2017-09-30". If not specified, the query version defaults to this value.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryVersion")]
    public string? QueryVersion { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the dynamic thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DynamicThingGroupsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingGroupProperties.ValueEquals(other.ThingGroupProperties)
            && IndexName.ValueEquals(other.IndexName)
            && QueryString.ValueEquals(other.QueryString)
            && QueryVersion.ValueEquals(other.QueryVersion)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingGroupProperties);
        hash.AddValue(IndexName);
        hash.AddValue(QueryString);
        hash.AddValue(QueryVersion);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
