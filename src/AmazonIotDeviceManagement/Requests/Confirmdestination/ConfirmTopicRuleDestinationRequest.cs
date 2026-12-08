using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Confirmdestination;

/// <summary>
/// The inputs of the ConfirmTopicRuleDestination operation.
/// </summary>
public sealed record ConfirmTopicRuleDestinationRequest
{
    /// <summary>
    /// The token used to confirm ownership or access to the topic rule confirmation URL.
    /// </summary>
    [StringLength(2048, MinimumLength = 1)]
    public required string ConfirmationToken { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
