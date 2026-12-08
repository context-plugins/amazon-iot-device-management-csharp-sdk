using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.CertificateApi;

/// <summary>
/// The inputs of the RegisterCertificate operation.
/// </summary>
public sealed record RegisterCertificateRequest
{
    /// <summary>
    /// &lt;p&gt;A boolean value that specifies if the certificate is set to active.&lt;/p&gt; &lt;p&gt;Valid values: &lt;code&gt;ACTIVE | INACTIVE&lt;/code&gt; &lt;/p&gt;
    /// </summary>
    public bool? SetAsActive { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required CertificateRegisterRequest Body { get; init; }
}
