using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Mitigationactions;

/// <summary>
/// The inputs of the CreateMitigationAction operation.
/// </summary>
public sealed record CreateMitigationActionRequest
{
    /// <summary>
    /// A friendly name for the action. Choose a friendly name that accurately describes the action (for example, &lt;code&gt;EnableLoggingAction&lt;/code&gt;).
    /// </summary>
    [MaxLength(128)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string ActionName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required MitigationactionsActionsRequest Body { get; init; }
}
