using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Parameters to define a mitigation action that adds a blank policy to restrict permissions.
/// </summary>
public record ReplaceDefaultPolicyVersionParams
{
    [JsonPropertyName("templateName")]
    public required PolicyTemplateNameReplaceDefaultPolicyVersionParams TemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
