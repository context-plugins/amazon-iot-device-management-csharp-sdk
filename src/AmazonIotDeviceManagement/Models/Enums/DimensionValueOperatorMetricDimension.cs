using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// Defines how the &lt;code&gt;dimensionValues&lt;/code&gt; of a dimension are interpreted. For example, for dimension type TOPIC_FILTER, the &lt;code&gt;IN&lt;/code&gt; operator, a message will be counted only if its topic matches one of the topic filters. With &lt;code&gt;NOT_IN&lt;/code&gt; operator, a message will be counted only if it doesn't match any of the topic filters. The operator is optional: if it's not provided (is &lt;code&gt;null&lt;/code&gt;), it will be interpreted as &lt;code&gt;IN&lt;/code&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DimensionValueOperatorMetricDimension>))]
public sealed class DimensionValueOperatorMetricDimension : OpenStringEnum<DimensionValueOperatorMetricDimension>
{
    private DimensionValueOperatorMetricDimension(string value) : base(value)
    {
    }

    public static readonly DimensionValueOperatorMetricDimension In = new("IN");

    public static readonly DimensionValueOperatorMetricDimension NotIn = new("NOT_IN");

    public TResult Match<TResult>(Func<TResult> onIn, Func<TResult> onNotIn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == In => onIn(),
            _ when this == NotIn => onNotIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onIn, Action onNotIn, Action<string> otherwise)
    {
        if (this == In) onIn();
        else if (this == NotIn) onNotIn();
        else otherwise(Value);
    }
}
