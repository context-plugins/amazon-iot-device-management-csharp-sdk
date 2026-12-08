using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Dimensions;

/// <summary>
/// The inputs of the DeleteDimension operation.
/// </summary>
public sealed record DeleteDimensionRequest
{
    /// <summary>
    /// The unique identifier for the dimension that you want to delete.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string Name { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
