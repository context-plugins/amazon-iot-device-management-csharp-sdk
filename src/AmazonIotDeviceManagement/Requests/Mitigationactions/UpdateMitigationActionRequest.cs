using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Mitigationactions;

/// <summary>
/// The inputs of the UpdateMitigationAction operation.
/// </summary>
public sealed record UpdateMitigationActionRequest
{
    /// <summary>
    /// The friendly name for the mitigation action. You cannot change the name by using &lt;code&gt;UpdateMitigationAction&lt;/code&gt;. Instead, you must delete and recreate the mitigation action with the new name.
    /// </summary>
    [MaxLength(128)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string ActionName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required MitigationactionsActionsRequestUpdateMitigationAction Body { get; init; }
}
