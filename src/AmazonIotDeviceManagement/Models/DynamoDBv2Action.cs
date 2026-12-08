using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// &lt;p&gt;Describes an action to write to a DynamoDB table.&lt;/p&gt; &lt;p&gt;This DynamoDB action writes each attribute in the message payload into it's own column in the DynamoDB table.&lt;/p&gt;
/// </summary>
public record DynamoDBv2Action
{
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("putItem")]
    public required PutItem PutItem
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
