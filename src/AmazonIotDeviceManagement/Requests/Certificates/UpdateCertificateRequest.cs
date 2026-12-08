using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.Certificates;

/// <summary>
/// The inputs of the UpdateCertificate operation.
/// </summary>
public sealed record UpdateCertificateRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public required string CertificateId { get; init; }

    /// <summary>
    /// &lt;p&gt;The new status.&lt;/p&gt; &lt;p&gt; &lt;b&gt;Note:&lt;/b&gt; Setting the status to PENDING_TRANSFER or PENDING_ACTIVATION will result in an exception being thrown. PENDING_TRANSFER and PENDING_ACTIVATION are statuses used internally by IoT. They are not intended for developer use.&lt;/p&gt; &lt;p&gt; &lt;b&gt;Note:&lt;/b&gt; The status value REGISTER_INACTIVE is deprecated and should not be used.&lt;/p&gt;
    /// </summary>
    public required CertificateStatus NewStatus { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
