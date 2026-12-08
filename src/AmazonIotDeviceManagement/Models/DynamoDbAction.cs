using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// &lt;p&gt;Describes an action to write to a DynamoDB table.&lt;/p&gt; &lt;p&gt;The &lt;code&gt;tableName&lt;/code&gt;, &lt;code&gt;hashKeyField&lt;/code&gt;, and &lt;code&gt;rangeKeyField&lt;/code&gt; values must match the values used when you created the table.&lt;/p&gt; &lt;p&gt;The &lt;code&gt;hashKeyValue&lt;/code&gt; and &lt;code&gt;rangeKeyvalue&lt;/code&gt; fields use a substitution template syntax. These templates provide data at runtime. The syntax is as follows: ${&lt;i&gt;sql-expression&lt;/i&gt;}.&lt;/p&gt; &lt;p&gt;You can specify any valid expression in a WHERE or SELECT clause, including JSON properties, comparisons, calculations, and functions. For example, the following field uses the third level of the topic:&lt;/p&gt; &lt;p&gt; &lt;code&gt;"hashKeyValue": "${topic(3)}"&lt;/code&gt; &lt;/p&gt; &lt;p&gt;The following field uses the timestamp:&lt;/p&gt; &lt;p&gt; &lt;code&gt;"rangeKeyValue": "${timestamp()}"&lt;/code&gt; &lt;/p&gt;
/// </summary>
public record DynamoDbAction
{
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operation")]
    public string? Operation { get; init; }

    [JsonPropertyName("hashKeyField")]
    public required string HashKeyField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("hashKeyValue")]
    public required string HashKeyValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashKeyType")]
    public DynamoKeyTypeVariantLxtxoa? HashKeyType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rangeKeyField")]
    public string? RangeKeyField { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rangeKeyValue")]
    public string? RangeKeyValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rangeKeyType")]
    public DynamoKeyTypeVariantCdvffn? RangeKeyType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadField")]
    public string? PayloadField { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
