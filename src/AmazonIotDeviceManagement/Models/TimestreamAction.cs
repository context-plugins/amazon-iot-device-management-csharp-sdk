using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// The Timestream rule action writes attributes (measures) from an MQTT message into an Amazon Timestream table. For more information, see the &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/timestream-rule-action.html"&gt;Timestream&lt;/a&gt; topic rule action documentation.
/// </summary>
public record TimestreamAction
{
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("databaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("dimensions")]
    [MinLength(1)]
    [MaxLength(128)]
    public required IReadOnlyList<TimestreamDimension> Dimensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public TimestampWithValue? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TimestreamAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && TableName.ValueEquals(other.TableName)
            && Dimensions.ValueEquals(other.Dimensions)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(DatabaseName);
        hash.AddValue(TableName);
        hash.AddValue(Dimensions);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
