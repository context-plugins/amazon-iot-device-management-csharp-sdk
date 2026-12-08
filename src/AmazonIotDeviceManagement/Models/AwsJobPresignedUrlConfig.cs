using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Configuration information for pre-signed URLs. Valid when &lt;code&gt;protocols&lt;/code&gt; contains HTTP.
/// </summary>
public record AwsJobPresignedUrlConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresInSec")]
    public int? ExpiresInSec { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
