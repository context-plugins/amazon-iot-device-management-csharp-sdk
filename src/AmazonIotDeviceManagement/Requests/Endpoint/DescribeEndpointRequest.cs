using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Endpoint;

/// <summary>
/// The inputs of the DescribeEndpoint operation.
/// </summary>
public sealed record DescribeEndpointRequest
{
    /// <summary>
    /// &lt;p&gt;The endpoint type. Valid endpoint types include:&lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;iot:Data&lt;/code&gt; - Returns a VeriSign signed data endpoint.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;iot:Data-ATS&lt;/code&gt; - Returns an ATS signed data endpoint.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;iot:CredentialProvider&lt;/code&gt; - Returns an IoT credentials provider API endpoint.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;iot:Jobs&lt;/code&gt; - Returns an IoT device management Jobs API endpoint.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt; &lt;p&gt;We strongly recommend that customers use the newer &lt;code&gt;iot:Data-ATS&lt;/code&gt; endpoint type to avoid issues related to the widespread distrust of Symantec certificate authorities.&lt;/p&gt;
    /// </summary>
    [MaxLength(128)]
    [RegularExpression("[\\s\\S]*")]
    public string? EndpointType { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
