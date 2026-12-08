using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;The status of the topic rule destination. Valid values are:&lt;/p&gt; &lt;dl&gt; &lt;dt&gt;IN_PROGRESS&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;A topic rule destination was created but has not been confirmed. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;IN_PROGRESS&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;. Calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt; causes a new confirmation challenge to be sent to your confirmation endpoint.&lt;/p&gt; &lt;/dd&gt; &lt;dt&gt;ENABLED&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;Confirmation was completed, and traffic to this destination is allowed. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;DISABLED&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;.&lt;/p&gt; &lt;/dd&gt; &lt;dt&gt;DISABLED&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;Confirmation was completed, and traffic to this destination is not allowed. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;ENABLED&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;.&lt;/p&gt; &lt;/dd&gt; &lt;dt&gt;ERROR&lt;/dt&gt; &lt;dd&gt; &lt;p&gt;Confirmation could not be completed, for example if the confirmation timed out. You can call &lt;code&gt;GetTopicRuleDestination&lt;/code&gt; for details about the error. You can set &lt;code&gt;status&lt;/code&gt; to &lt;code&gt;IN_PROGRESS&lt;/code&gt; by calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt;. Calling &lt;code&gt;UpdateTopicRuleDestination&lt;/code&gt; causes a new confirmation challenge to be sent to your confirmation endpoint.&lt;/p&gt; &lt;/dd&gt; &lt;/dl&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TopicRuleDestinationStatusVariantHqukzz>))]
public sealed class TopicRuleDestinationStatusVariantHqukzz : OpenStringEnum<TopicRuleDestinationStatusVariantHqukzz>
{
    private TopicRuleDestinationStatusVariantHqukzz(string value) : base(value)
    {
    }

    public static readonly TopicRuleDestinationStatusVariantHqukzz Enabled = new("ENABLED");

    public static readonly TopicRuleDestinationStatusVariantHqukzz InProgress = new("IN_PROGRESS");

    public static readonly TopicRuleDestinationStatusVariantHqukzz Disabled = new("DISABLED");

    public static readonly TopicRuleDestinationStatusVariantHqukzz Error = new("ERROR");

    public static readonly TopicRuleDestinationStatusVariantHqukzz Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onInProgress,
        Func<TResult> onDisabled,
        Func<TResult> onError,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Disabled => onDisabled(),
            _ when this == Error => onError(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onInProgress,
        Action onDisabled,
        Action onError,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == InProgress) onInProgress();
        else if (this == Disabled) onDisabled();
        else if (this == Error) onError();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
