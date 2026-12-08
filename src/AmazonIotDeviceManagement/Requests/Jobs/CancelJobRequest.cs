using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Jobs;

/// <summary>
/// The inputs of the CancelJob operation.
/// </summary>
public sealed record CancelJobRequest
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string JobId { get; init; }

    /// <summary>
    /// &lt;p&gt;(Optional) If &lt;code&gt;true&lt;/code&gt; job executions with status "IN_PROGRESS" and "QUEUED" are canceled, otherwise only job executions with status "QUEUED" are canceled. The default is &lt;code&gt;false&lt;/code&gt;.&lt;/p&gt; &lt;p&gt;Canceling a job which is "IN_PROGRESS", will cause a device which is executing the job to be unable to update the job execution status. Use caution and ensure that each device executing a job which is canceled is able to recover to a valid state.&lt;/p&gt;
    /// </summary>
    public bool? Force { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required JobsCancelRequest Body { get; init; }
}
