using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Indices;

/// <summary>
/// The inputs of the GetStatistics operation.
/// </summary>
public sealed record GetStatisticsRequest
{
    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required IndicesStatisticsRequest Body { get; init; }
}
