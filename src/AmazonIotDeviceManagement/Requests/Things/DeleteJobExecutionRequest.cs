using System.ComponentModel.DataAnnotations;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the DeleteJobExecution operation.
/// </summary>
public sealed record DeleteJobExecutionRequest
{
    /// <summary>
    /// The ID of the job whose execution on a particular device will be deleted.
    /// </summary>
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the thing whose job execution will be deleted.
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingName { get; init; }

    /// <summary>
    /// &lt;p&gt;The ID of the job execution to be deleted. The &lt;code&gt;executionNumber&lt;/code&gt; refers to the execution of a particular job on a particular device.&lt;/p&gt; &lt;p&gt;Note that once a job execution is deleted, the &lt;code&gt;executionNumber&lt;/code&gt; may be reused by IoT, so be sure you get and use the correct value here.&lt;/p&gt;
    /// </summary>
    public required int ExecutionNumber { get; init; }

    /// <summary>
    /// &lt;p&gt;(Optional) When true, you can delete a job execution which is "IN_PROGRESS". Otherwise, you can only delete a job execution which is in a terminal state ("SUCCEEDED", "FAILED", "REJECTED", "REMOVED" or "CANCELED") or an exception will occur. The default is false.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Deleting a job execution which is "IN_PROGRESS", will cause the device to be unable to access job information or update the job execution status. Use caution and ensure that the device is able to recover to a valid state.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    public bool? Force { get; init; }

    /// <summary>
    /// &lt;p&gt;The namespace used to indicate that a job is a customer-managed job.&lt;/p&gt; &lt;p&gt;When you specify a value for this parameter, Amazon Web Services IoT Core sends jobs notifications to MQTT topics that contain the value in the following format.&lt;/p&gt; &lt;p&gt; &lt;code&gt;$aws/things/&lt;i&gt;THING_NAME&lt;/i&gt;/jobs/&lt;i&gt;JOB_ID&lt;/i&gt;/notify-namespace-&lt;i&gt;NAMESPACE_ID&lt;/i&gt;/&lt;/code&gt; &lt;/p&gt; &lt;note&gt; &lt;p&gt;The &lt;code&gt;namespaceId&lt;/code&gt; feature is in public preview.&lt;/p&gt; &lt;/note&gt;
    /// </summary>
    [RegularExpression("[a-zA-Z0-9_-]+")]
    public string? NamespaceId { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }
}
