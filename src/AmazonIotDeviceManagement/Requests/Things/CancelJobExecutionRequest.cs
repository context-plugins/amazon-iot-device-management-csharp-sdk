using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the CancelJobExecution operation.
/// </summary>
public sealed record CancelJobExecutionRequest
{
    /// <summary>
    /// The ID of the job to be canceled.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the thing whose execution of the job will be canceled.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingName { get; init; }

    /// <summary>
    /// &lt;p&gt;(Optional) If &lt;code&gt;true&lt;/code&gt; the job execution will be canceled if it has status IN_PROGRESS or QUEUED, otherwise the job execution will be canceled only if it has status QUEUED. If you attempt to cancel a job execution that is IN_PROGRESS, and you do not set &lt;code&gt;force&lt;/code&gt; to &lt;code&gt;true&lt;/code&gt;, then an &lt;code&gt;InvalidStateTransitionException&lt;/code&gt; will be thrown. The default is &lt;code&gt;false&lt;/code&gt;.&lt;/p&gt; &lt;p&gt;Canceling a job execution which is "IN_PROGRESS", will cause the device to be unable to update the job execution status. Use caution and ensure that the device is able to recover to a valid state.&lt;/p&gt;
    /// </summary>
    public bool? Force { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required ThingsJobsCancelRequest Body { get; init; }
}
