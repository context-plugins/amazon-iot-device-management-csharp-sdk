using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type of the dimension.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionTypeVariantEljifm>))]
public sealed class DimensionTypeVariantEljifm : OpenStringEnum<DimensionTypeVariantEljifm>
{
    private DimensionTypeVariantEljifm(string value) : base(value)
    {
    }

    public static readonly DimensionTypeVariantEljifm TopicFilter = new("TOPIC_FILTER");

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
