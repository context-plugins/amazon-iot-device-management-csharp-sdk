using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditFindings operation.
/// </summary>
public sealed record ListAuditFindingsRequest
{
    /// <summary>
    /// Pagination limit
    /// </summary>
    public string? MaxResults { get; init; }

    /// <summary>
    /// Pagination token
    /// </summary>
    public string? NextToken { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required AuditFindingsRequest Body { get; init; }
}
