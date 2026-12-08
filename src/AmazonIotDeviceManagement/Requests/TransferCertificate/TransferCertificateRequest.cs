using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.TransferCertificate;

/// <summary>
/// The inputs of the TransferCertificateInvoke operation.
/// </summary>
public sealed record TransferCertificateRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("(0x)?[a-fA-F0-9]+")]
    public required string CertificateId { get; init; }

    /// <summary>
    /// The Amazon Web Services account.
    /// </summary>
    [StringLength(12, MinimumLength = 12)]
    [RegularExpression("[0-9]+")]
    public required string TargetAwsAccount { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required TransferCertificateTargetAwsAccountRequest Body { get; init; }
}
