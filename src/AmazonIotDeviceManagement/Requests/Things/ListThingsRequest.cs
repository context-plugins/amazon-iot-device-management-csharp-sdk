using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Core.Validation.Attributes;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the ListThings operation.
/// </summary>
public sealed record ListThingsRequest
{
    /// <summary>
    /// To retrieve the next set of results, the &lt;code&gt;nextToken&lt;/code&gt; value from a previous response; otherwise &lt;b&gt;null&lt;/b&gt; to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    [Minimum(1)]
    [Maximum(250)]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The attribute name used to search for things.
    /// </summary>
    [MaxLength(128)]
    [RegularExpression("[a-zA-Z0-9_.,@/:#-]+")]
    public string? AttributeName { get; init; }

    /// <summary>
    /// The attribute value used to search for things.
    /// </summary>
    [MaxLength(800)]
    [RegularExpression("[a-zA-Z0-9_.,@/:#-]*")]
    public string? AttributeValue { get; init; }

    /// <summary>
    /// The name of the thing type used to search for things.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public string? ThingTypeName { get; init; }

    /// <summary>
    /// &lt;p&gt;When &lt;code&gt;true&lt;/code&gt;, the action returns the thing resources with attribute values that start with the &lt;code&gt;attributeValue&lt;/code&gt; provided.&lt;/p&gt; &lt;p&gt;When &lt;code&gt;false&lt;/code&gt;, or not present, the action returns only the thing resources with attribute values that match the entire &lt;code&gt;attributeValue&lt;/code&gt; provided. &lt;/p&gt;
    /// </summary>
    public bool? UsePrefixAttributeValue { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
