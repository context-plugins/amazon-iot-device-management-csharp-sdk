using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ProvisioningTemplatesVersionsRequest
{
    /// <summary>
    /// The JSON formatted contents of the provisioning template.
    /// </summary>
    [JsonPropertyName("templateBody")]
    [StringLength(10240, MinimumLength = 0)]
    [RegularExpression("[\\s\\S]*")]
    public required string TemplateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
