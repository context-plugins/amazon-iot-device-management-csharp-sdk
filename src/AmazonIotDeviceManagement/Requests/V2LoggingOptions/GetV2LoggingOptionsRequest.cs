namespace AmazonIotDeviceManagement.Requests.V2LoggingOptions;

/// <summary>
/// The inputs of the GetV2LoggingOptions operation.
/// </summary>
public sealed record GetV2LoggingOptionsRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
