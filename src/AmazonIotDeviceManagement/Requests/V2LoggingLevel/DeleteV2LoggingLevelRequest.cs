using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.V2LoggingLevel;

/// <summary>
/// The inputs of the DeleteV2LoggingLevel operation.
/// </summary>
public sealed record DeleteV2LoggingLevelRequest
{
    /// <summary>
    /// The type of resource for which you are configuring logging. Must be &lt;code&gt;THING_Group&lt;/code&gt;.
    /// </summary>
    public required LogTargetType TargetType { get; init; }

    /// <summary>
    /// The name of the resource for which you are configuring logging.
    /// </summary>
    public required string TargetName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
