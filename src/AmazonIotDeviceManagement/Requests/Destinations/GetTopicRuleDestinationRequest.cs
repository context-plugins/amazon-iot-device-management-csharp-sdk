namespace AmazonIotDeviceManagement.Requests.Destinations;

/// <summary>
/// The inputs of the GetTopicRuleDestination operation.
/// </summary>
public sealed record GetTopicRuleDestinationRequest
{
    /// <summary>
    /// The ARN of the topic rule destination.
    /// </summary>
    public required string Arn { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
