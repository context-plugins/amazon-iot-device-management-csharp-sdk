using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Models;

public record DestinationsRequestUpdateTopicRuleDestination
{
    /// <summary>
    /// The ARN of the topic rule destination.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// &lt;p&gt;The status of the topic rule destination. Valid values are:&lt;/p&gt; &lt;dl&gt; &lt;dt&gt;IN_PROGRESS&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;A topic rule destination was created but has not been confirmed. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;IN_PROGRESS&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;. Calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt; causes a new confirmation challenge to be sent to your confirmation endpoint.&lt;/p&gt; &lt;/dd&gt; &lt;dt&gt;ENABLED&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;Confirmation was completed, and traffic to this destination is allowed. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;DISABLED&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;.&lt;/p&gt; &lt;/dd&gt; &lt;dt&gt;DISABLED&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;Confirmation was completed, and traffic to this destination is not allowed. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;ENABLED&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;.&lt;/p&gt; &lt;/dd&gt; &lt;dt&gt;ERROR&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;Confirmation could not be completed, for example if the confirmation timed out. You can call &lt;code&gt;GetTopicRuleDestination&lt;/code&gt; for details about the error. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;IN_PROGRESS&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;. Calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt; causes a new confirmation challenge to be sent to your confirmation endpoint.&lt;/p&gt; &lt;/dd&gt; &lt;/dl&gt;
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsIoTDestinationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
