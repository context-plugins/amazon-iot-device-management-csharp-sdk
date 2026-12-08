using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record DefaultAuthorizerRequest
{
    /// <summary>
    /// The authorizer name.
    /// </summary>
    [JsonPropertyName("authorizerName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[\\w=,@-]+")]
    public required string AuthorizerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
