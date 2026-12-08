using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The name of the aggregation type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregationTypeNameAggregationType>))]
public sealed class AggregationTypeNameAggregationType : OpenStringEnum<AggregationTypeNameAggregationType>
{
    private AggregationTypeNameAggregationType(string value) : base(value)
    {
    }

    public static readonly AggregationTypeNameAggregationType Statistics = new("Statistics");

    public static readonly AggregationTypeNameAggregationType Percentiles = new("Percentiles");

    public static readonly AggregationTypeNameAggregationType Cardinality = new("Cardinality");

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
