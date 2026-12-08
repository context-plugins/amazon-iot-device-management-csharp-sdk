using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.JobTemplates;

/// <summary>
/// The inputs of the DeleteJobTemplate operation.
/// </summary>
public sealed record DeleteJobTemplateRequest
{
    /// <summary>
    /// The unique identifier of the job template to delete.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string JobTemplateId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
