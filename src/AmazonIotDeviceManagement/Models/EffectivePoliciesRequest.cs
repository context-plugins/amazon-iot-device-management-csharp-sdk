using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record EffectivePoliciesRequest
{
    /// <summary>
    /// The principal. Valid principals are CertificateArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:cert/&lt;i&gt;certificateId&lt;/i&gt;), thingGroupArn (arn:aws:iot:&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;accountId&lt;/i&gt;:thinggroup/&lt;i&gt;groupName&lt;/i&gt;) and CognitoId (&lt;i&gt;region&lt;/i&gt;:&lt;i&gt;id&lt;/i&gt;).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principal")]
    public string? Principal { get; init; }

    /// <summary>
    /// The Cognito identity pool ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cognitoIdentityPoolId")]
    public string? CognitoIdentityPoolId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
