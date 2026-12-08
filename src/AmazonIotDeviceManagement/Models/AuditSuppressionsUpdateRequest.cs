using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record AuditSuppressionsUpdateRequest
{
    /// <summary>
    /// An audit check name. Checks must be enabled for your account. (Use &lt;code&gt;DescribeAccountAuditConfiguration&lt;/code&gt; to see the list of all checks, including those that are enabled or use &lt;code&gt;UpdateAccountAuditConfiguration&lt;/code&gt; to select which checks are enabled.)
    /// </summary>
    [JsonPropertyName("checkName")]
    public required string CheckName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information that identifies the noncompliant resource.
    /// </summary>
    [JsonPropertyName("resourceIdentifier")]
    public required ResourceIdentifier ResourceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expiration date (epoch timestamp in seconds) that you want the suppression to adhere to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// Indicates whether a suppression should exist indefinitely or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressIndefinitely")]
    public bool? SuppressIndefinitely { get; init; }

    /// <summary>
    /// The description of the audit suppression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(1000)]
    [RegularExpression("[\\p{Graph}\\x20]*")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
