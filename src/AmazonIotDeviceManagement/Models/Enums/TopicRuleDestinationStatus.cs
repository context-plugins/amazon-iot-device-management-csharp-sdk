using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TopicRuleDestinationStatus>))]
public sealed class TopicRuleDestinationStatus : OpenStringEnum<TopicRuleDestinationStatus>
{
    private TopicRuleDestinationStatus(string value) : base(value)
    {
    }

    public static readonly TopicRuleDestinationStatus Enabled = new("ENABLED");

    public static readonly TopicRuleDestinationStatus InProgress = new("IN_PROGRESS");

    public static readonly TopicRuleDestinationStatus Disabled = new("DISABLED");

    public static readonly TopicRuleDestinationStatus Error = new("ERROR");

    public static readonly TopicRuleDestinationStatus Deleting = new("DELETING");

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
