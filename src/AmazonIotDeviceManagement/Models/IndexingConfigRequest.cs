using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record IndexingConfigRequest
{
    /// <summary>
    /// The thing indexing configuration. For more information, see &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/managing-index.html"&gt;Managing Thing Indexing&lt;/a&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingIndexingConfiguration")]
    public ThingIndexingConfigurationIndexingConfigRequest? ThingIndexingConfiguration { get; init; }

    /// <summary>
    /// Thing group indexing configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupIndexingConfiguration")]
    public ThingGroupIndexingConfigurationIndexingConfigRequest? ThingGroupIndexingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
