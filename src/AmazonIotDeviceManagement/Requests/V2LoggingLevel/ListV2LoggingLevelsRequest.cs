using AmazonIotDeviceManagement.Core.Validation.Attributes;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.V2LoggingLevel;

/// <summary>
/// The inputs of the ListV2LoggingLevels operation.
/// </summary>
public sealed record ListV2LoggingLevelsRequest
{
    /// <summary>
    /// The type of resource for which you are configuring logging. Must be &lt;code&gt;THING_Group&lt;/code&gt;.
    /// </summary>
    public LogTargetType? TargetType { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the &lt;code&gt;nextToken&lt;/code&gt; value from a previous response; otherwise &lt;b&gt;null&lt;/b&gt; to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
