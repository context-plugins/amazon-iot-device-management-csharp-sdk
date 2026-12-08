using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ThingTypesDeprecateRequest
{
    /// <summary>
    /// Whether to undeprecate a deprecated thing type. If &lt;b&gt;true&lt;/b&gt;, the thing type will not be deprecated anymore and you can associate it with things.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("undoDeprecate")]
    public bool? UndoDeprecate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
