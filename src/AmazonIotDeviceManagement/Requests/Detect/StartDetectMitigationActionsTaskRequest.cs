using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Detect;

/// <summary>
/// The inputs of the StartDetectMitigationActionsTask operation.
/// </summary>
public sealed record StartDetectMitigationActionsTaskRequest
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string TaskId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required DetectMitigationactionsTasksRequest Body { get; init; }
}
