using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record HeadersAwsIoTRulesApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadFormatIndicator")]
    [StringLength(1024, MinimumLength = 0)]
    public string? PayloadFormatIndicator { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentType")]
    [StringLength(1024, MinimumLength = 0)]
    public string? ContentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseTopic")]
    [StringLength(1024, MinimumLength = 0)]
    public string? ResponseTopic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("correlationData")]
    [StringLength(1024, MinimumLength = 0)]
    public string? CorrelationData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageExpiry")]
    [StringLength(1024, MinimumLength = 0)]
    public string? MessageExpiry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userProperties")]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<UserProperty>? UserProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HeadersAwsIoTRulesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PayloadFormatIndicator.ValueEquals(other.PayloadFormatIndicator)
            && ContentType.ValueEquals(other.ContentType)
            && ResponseTopic.ValueEquals(other.ResponseTopic)
            && CorrelationData.ValueEquals(other.CorrelationData)
            && MessageExpiry.ValueEquals(other.MessageExpiry)
            && UserProperties.ValueEquals(other.UserProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PayloadFormatIndicator);
        hash.AddValue(ContentType);
        hash.AddValue(ResponseTopic);
        hash.AddValue(CorrelationData);
        hash.AddValue(MessageExpiry);
        hash.AddValue(UserProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
