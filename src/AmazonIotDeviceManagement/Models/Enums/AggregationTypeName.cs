using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AggregationTypeName>))]
public sealed class AggregationTypeName : OpenStringEnum<AggregationTypeName>
{
    private AggregationTypeName(string value) : base(value)
    {
    }

    public static readonly AggregationTypeName Statistics = new("Statistics");

    public static readonly AggregationTypeName Percentiles = new("Percentiles");

    public static readonly AggregationTypeName Cardinality = new("Cardinality");

    public TResult Match<TResult>(Func<TResult> onStatistics,
        Func<TResult> onPercentiles,
        Func<TResult> onCardinality,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Statistics => onStatistics(),
            _ when this == Percentiles => onPercentiles(),
            _ when this == Cardinality => onCardinality(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatistics, Action onPercentiles, Action onCardinality, Action<string> otherwise)
    {
        if (this == Statistics) onStatistics();
        else if (this == Percentiles) onPercentiles();
        else if (this == Cardinality) onCardinality();
        else otherwise(Value);
    }
}
