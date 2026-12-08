using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record CustomMetricRequest
{
    /// <summary>
    /// The friendly name in the console for the custom metric. This name doesn't have to be unique. Don't use this name as the metric identifier in the device metric report. You can update the friendly name after you define it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    [MaxLength(128)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// &lt;p&gt; The type of the custom metric. &lt;/p&gt; &lt;important&gt; &lt;p&gt;The type &lt;code&gt;number&lt;/code&gt; only takes a single metric value as an input, but when you submit the metrics value in the DeviceMetrics report, you must pass it as an array with a single value.&lt;/p&gt; &lt;/important&gt;
    /// </summary>
    [JsonPropertyName("metricType")]
    public required MetricType MetricType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metadata that can be used to manage the custom metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Each custom metric must have a unique client request token. If you try to create a new custom metric that already exists with a different token, an exception occurs. If you omit this value, Amazon Web Services SDKs will automatically generate a unique client request.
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

    public virtual bool Equals(CustomMetricRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && MetricType.ValueEquals(other.MetricType)
            && Tags.ValueEquals(other.Tags)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(MetricType);
        hash.AddValue(Tags);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
