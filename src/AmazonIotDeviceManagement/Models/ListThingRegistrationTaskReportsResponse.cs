using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record ListThingRegistrationTaskReportsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceLinks")]
    public IReadOnlyList<string>? ResourceLinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reportType")]
    public ReportTypeListThingRegistrationTaskReportsResponse? ReportType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListThingRegistrationTaskReportsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceLinks.ValueEquals(other.ResourceLinks)
            && ReportType.ValueEquals(other.ReportType)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceLinks);
        hash.AddValue(ReportType);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
