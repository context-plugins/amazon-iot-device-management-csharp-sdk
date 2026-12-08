using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Rules;

/// <summary>
/// The inputs of the DisableTopicRule operation.
/// </summary>
public sealed record DisableTopicRuleRequest
{
    /// <summary>
    /// The name of the rule to disable.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_]+$")]
    public required string RuleName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
