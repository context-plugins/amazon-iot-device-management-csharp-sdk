using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the CancelAuditTask operation.
/// </summary>
public sealed record CancelAuditTaskRequest
{
    /// <summary>
    /// The ID of the audit you want to cancel. You can only cancel an audit that is "IN_PROGRESS".
    /// </summary>
    [StringLength(40, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9\\-]+")]
    public required string TaskId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
