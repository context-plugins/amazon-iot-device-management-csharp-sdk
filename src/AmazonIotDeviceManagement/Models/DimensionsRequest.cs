using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DimensionsRequest
{
    /// <summary>
    /// Specifies the type of dimension. Supported types: &lt;code&gt;TOPIC_FILTER.&lt;/code&gt;
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "TOPIC_FILTER";

    /// <summary>
    /// Specifies the value or list of values for the dimension. For &lt;code&gt;TOPIC_FILTER&lt;/code&gt; dimensions, this is a pattern used to match the MQTT topic (for example, "admin/#").
    /// </summary>
    [JsonPropertyName("stringValues")]
    [MinLength(1)]
    [MaxLength(100)]
    public required IReadOnlyList<string> StringValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metadata that can be used to manage the dimension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Each dimension must have a unique client request token. If you try to create a new dimension with the same token as a dimension that already exists, an exception occurs. If you omit this value, Amazon Web Services SDKs will automatically generate a unique client request.
    /// </summary>
    [JsonPropertyName("clientRequestToken")]
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9-_]+$")]
    public required string ClientRequestToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DimensionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && StringValues.ValueEquals(other.StringValues)
            && Tags.ValueEquals(other.Tags)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(StringValues);
        hash.AddValue(Tags);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
