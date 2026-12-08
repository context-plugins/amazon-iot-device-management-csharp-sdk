using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Dimensions;

/// <summary>
/// The inputs of the UpdateDimension operation.
/// </summary>
public sealed record UpdateDimensionRequest
{
    /// <summary>
    /// A unique identifier for the dimension. Choose something that describes the type and value to make it easy to remember what it does.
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

    public required DimensionsRequestUpdateDimension Body { get; init; }
}
