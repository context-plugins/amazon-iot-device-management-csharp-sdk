using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuthorizerTestRequest
{
    /// <summary>
    /// The token returned by your custom authentication service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token")]
    [StringLength(6144, MinimumLength = 1)]
    [RegularExpression("[\\s\\S]*")]
    public string? Token { get; init; }

    /// <summary>
    /// The signature made with the token and your custom authentication service's private key. This value must be Base-64-encoded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenSignature")]
    [StringLength(2560, MinimumLength = 1)]
    [RegularExpression("[A-Za-z0-9+/]+={0,2}")]
    public string? TokenSignature { get; init; }

    /// <summary>
    /// Specifies the HTTP context to use for the test authorizer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpContext")]
    public HttpContext? HttpContext { get; init; }

    /// <summary>
    /// Specifies the MQTT context to use for the test authorizer request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mqttContext")]
    public MqttContext? MqttContext { get; init; }

    /// <summary>
    /// Specifies the TLS context to use for the test authorizer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tlsContext")]
    public TlsContext? TlsContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
