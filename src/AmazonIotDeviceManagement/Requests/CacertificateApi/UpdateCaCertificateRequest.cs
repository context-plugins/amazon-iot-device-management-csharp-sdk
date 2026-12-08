using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Requests.CacertificateApi;

/// <summary>
/// The inputs of the UpdateCaCertificate operation.
/// </summary>
public sealed record UpdateCaCertificateRequest
{
    /// <summary>
    /// The CA certificate identifier.
    /// </summary>
    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public required string CaCertificateId { get; init; }

    /// <summary>
    /// &lt;p&gt;The updated status of the CA certificate.&lt;/p&gt; &lt;p&gt; &lt;b&gt;Note:&lt;/b&gt; The status value REGISTER_INACTIVE is deprecated and should not be used.&lt;/p&gt;
    /// </summary>
    public CaCertificateStatus? NewStatus { get; init; }

    /// <summary>
    /// The new value for the auto registration status. Valid values are: "ENABLE" or "DISABLE".
    /// </summary>
    public AutoRegistrationStatus? NewAutoRegistrationStatus { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required CacertificateRequest Body { get; init; }
}
