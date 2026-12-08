using System.ComponentModel.DataAnnotations;
using AmazonIotDeviceManagement.Models;

namespace AmazonIotDeviceManagement.Requests.Things;

/// <summary>
/// The inputs of the UpdateThing operation.
/// </summary>
public sealed record UpdateThingRequest
{
    /// <summary>
    /// &lt;p&gt;The name of the thing to update.&lt;/p&gt; &lt;p&gt;You can't change a thing's name. To change a thing's name, you must create a new thing, give it the new name, and then delete the old thing.&lt;/p&gt;
    /// </summary>
    [StringLength(128, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9:_-]+")]
    public required string ThingName { get; init; }

    public string? XAmzContentSha256 { get; init; }

    public string? XAmzDate { get; init; }

    public string? XAmzAlgorithm { get; init; }

    public string? XAmzCredential { get; init; }

    public string? XAmzSecurityToken { get; init; }

    public string? XAmzSignature { get; init; }

    public string? XAmzSignedHeaders { get; init; }

    public required ThingsRequestUpdateThing Body { get; init; }
}
