using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Send data to an HTTPS endpoint.
/// </summary>
public record HttpAction
{
    [JsonPropertyName("url")]
    [MaxLength(2000)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationUrl")]
    [MaxLength(2000)]
    public string? ConfirmationUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    [MinLength(0)]
    [MaxLength(100)]
    public IReadOnlyList<HttpActionHeader>? Headers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auth")]
    public Auth? Auth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HttpAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && ConfirmationUrl.ValueEquals(other.ConfirmationUrl)
            && Headers.ValueEquals(other.Headers)
            && Auth.ValueEquals(other.Auth)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(ConfirmationUrl);
        hash.AddValue(Headers);
        hash.AddValue(Auth);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
