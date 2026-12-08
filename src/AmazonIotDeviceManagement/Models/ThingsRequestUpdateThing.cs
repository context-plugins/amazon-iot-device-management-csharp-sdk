using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ThingsRequestUpdateThing
{
    /// <summary>
    /// The name of the thing type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeName")]
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingTypeName { get; init; }

    /// <summary>
    /// The attribute payload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributePayload")]
    public AttributePayload? AttributePayload { get; init; }

    /// <summary>
    /// The expected version of the thing record in the registry. If the version of the record in the registry does not match the expected version specified in the request, the &lt;code&gt;UpdateThing&lt;/code&gt; request is rejected with a &lt;code&gt;VersionConflictException&lt;/code&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedVersion")]
    public int? ExpectedVersion { get; init; }

    /// <summary>
    /// Remove a thing type association. If &lt;b&gt;true&lt;/b&gt;, the association is removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeThingType")]
    public bool? RemoveThingType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
