using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Rules;

/// <summary>
/// The inputs of the ListTopicRules operation.
/// </summary>
public sealed record ListTopicRulesRequest
{
    /// <summary>
    /// The topic.
    /// </summary>
    public string? Topic { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    [Minimum(1)]
    [Maximum(10000)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the &lt;code&gt;nextToken&lt;/code&gt; value from a previous response; otherwise &lt;b&gt;null&lt;/b&gt; to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Specifies whether the rule is disabled.
    /// </summary>
    public bool? RuleDisabled { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
