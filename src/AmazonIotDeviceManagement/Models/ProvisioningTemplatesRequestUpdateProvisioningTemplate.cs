using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ProvisioningTemplatesRequestUpdateProvisioningTemplate
{
    /// <summary>
    /// The description of the provisioning template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(500, MinimumLength = 0)]
    [RegularExpression("[^\\p{C}]*")]
    public string? Description { get; init; }

    /// <summary>
    /// True to enable the provisioning template, otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The ID of the default provisioning template version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultVersionId")]
    public int? DefaultVersionId { get; init; }

    /// <summary>
    /// The ARN of the role associated with the provisioning template. This IoT role grants permission to provision a device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisioningRoleArn")]
    [StringLength(2048, MinimumLength = 20)]
    public string? ProvisioningRoleArn { get; init; }

    /// <summary>
    /// Structure that contains &lt;code&gt;payloadVersion&lt;/code&gt; and &lt;code&gt;targetArn&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preProvisioningHook")]
    public PreProvisioningHookProvisioningTemplatesRequest? PreProvisioningHook { get; init; }

    /// <summary>
    /// Removes pre-provisioning hook template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removePreProvisioningHook")]
    public bool? RemovePreProvisioningHook { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
