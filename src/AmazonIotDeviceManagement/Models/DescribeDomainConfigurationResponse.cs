using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DescribeDomainConfigurationResponse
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
    [JsonPropertyName("domainName")]
    [StringLength(253, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public string? DomainName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificates")]
    public IReadOnlyList<ServerCertificateSummary>? ServerCertificates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfig")]
    public AuthorizerConfigDescribeDomainConfigurationResponse? AuthorizerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationStatus")]
    public DomainConfigurationStatusDescribeDomainConfigurationResponse? DomainConfigurationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceType")]
    public ServiceTypeVariantJfilnd? ServiceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainType")]
    public DomainTypeDescribeDomainConfigurationResponse? DomainType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatusChangeDate")]
    public DateTimeOffset? LastStatusChangeDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDomainConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainConfigurationName.ValueEquals(other.DomainConfigurationName)
            && DomainConfigurationArn.ValueEquals(other.DomainConfigurationArn)
            && DomainName.ValueEquals(other.DomainName)
            && ServerCertificates.ValueEquals(other.ServerCertificates)
            && AuthorizerConfig.ValueEquals(other.AuthorizerConfig)
            && DomainConfigurationStatus.ValueEquals(other.DomainConfigurationStatus)
            && ServiceType.ValueEquals(other.ServiceType)
            && DomainType.ValueEquals(other.DomainType)
            && LastStatusChangeDate.ValueEquals(other.LastStatusChangeDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainConfigurationName);
        hash.AddValue(DomainConfigurationArn);
        hash.AddValue(DomainName);
        hash.AddValue(ServerCertificates);
        hash.AddValue(AuthorizerConfig);
        hash.AddValue(DomainConfigurationStatus);
        hash.AddValue(ServiceType);
        hash.AddValue(DomainType);
        hash.AddValue(LastStatusChangeDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
