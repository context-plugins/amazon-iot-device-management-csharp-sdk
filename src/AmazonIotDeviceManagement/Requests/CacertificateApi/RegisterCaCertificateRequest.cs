using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.CacertificateApi;

/// <summary>
/// The inputs of the RegisterCaCertificate operation.
/// </summary>
public sealed record RegisterCaCertificateRequest
{
    /// <summary>
    /// &lt;p&gt;A boolean value that specifies if the CA certificate is set to active.&lt;/p&gt; &lt;p&gt;Valid values: &lt;code&gt;ACTIVE | INACTIVE&lt;/code&gt; &lt;/p&gt;
    /// </summary>
    public bool? SetAsActive { get; init; }

    /// <summary>
    /// Allows this CA certificate to be used for auto registration of device certificates.
    /// </summary>
    public bool? AllowAutoRegistration { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required CacertificateRequestRegisterCaCertificate Body { get; init; }
}
