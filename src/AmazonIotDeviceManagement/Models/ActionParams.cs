using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ActionParams
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateDeviceCertificateParams")]
    public UpdateDeviceCertificateParamsVariantLninyx? UpdateDeviceCertificateParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateCACertificateParams")]
    public UpdateCaCertificateParamsVariantCtvkrf? UpdateCaCertificateParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addThingsToThingGroupParams")]
    public AddThingsToThingGroupParamsVariantHeqjjq? AddThingsToThingGroupParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replaceDefaultPolicyVersionParams")]
    public ReplaceDefaultPolicyVersionParamsVariantItpawt? ReplaceDefaultPolicyVersionParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableIoTLoggingParams")]
    public EnableIoTLoggingParamsVariantGknfia? EnableIoTLoggingParams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publishFindingToSnsParams")]
    public PublishFindingToSnsParamsVariantStofzm? PublishFindingToSnsParams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
