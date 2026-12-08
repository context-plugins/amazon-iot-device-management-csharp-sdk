using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DimensionType>))]
public sealed class DimensionType : OpenStringEnum<DimensionType>
{
    private DimensionType(string value) : base(value)
    {
    }

    public static readonly DimensionType TopicFilter = new("TOPIC_FILTER");

    public TResult Match<TResult>(Func<TResult> onTopicFilter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TopicFilter => onTopicFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopicFilter, Action<string> otherwise)
    {
        if (this == TopicFilter) onTopicFilter();
        else otherwise(Value);
    }
}
