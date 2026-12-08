using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ComparisonOperator>))]
public sealed class ComparisonOperator : OpenStringEnum<ComparisonOperator>
{
    private ComparisonOperator(string value) : base(value)
    {
    }

    public static readonly ComparisonOperator LessThan = new("less-than");

    public static readonly ComparisonOperator LessThanEquals = new("less-than-equals");

    public static readonly ComparisonOperator GreaterThan = new("greater-than");

    public static readonly ComparisonOperator GreaterThanEquals = new("greater-than-equals");

    public static readonly ComparisonOperator InCidrSet = new("in-cidr-set");

    public static readonly ComparisonOperator NotInCidrSet = new("not-in-cidr-set");

    public static readonly ComparisonOperator InPortSet = new("in-port-set");

    public static readonly ComparisonOperator NotInPortSet = new("not-in-port-set");

    public static readonly ComparisonOperator InSet = new("in-set");

    public static readonly ComparisonOperator NotInSet = new("not-in-set");

    public TResult Match<TResult>(Func<TResult> onLessThan,
        Func<TResult> onLessThanEquals,
        Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanEquals,
        Func<TResult> onInCidrSet,
        Func<TResult> onNotInCidrSet,
        Func<TResult> onInPortSet,
        Func<TResult> onNotInPortSet,
        Func<TResult> onInSet,
        Func<TResult> onNotInSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanEquals => onLessThanEquals(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanEquals => onGreaterThanEquals(),
            _ when this == InCidrSet => onInCidrSet(),
            _ when this == NotInCidrSet => onNotInCidrSet(),
            _ when this == InPortSet => onInPortSet(),
            _ when this == NotInPortSet => onNotInPortSet(),
            _ when this == InSet => onInSet(),
            _ when this == NotInSet => onNotInSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onLessThan,
        Action onLessThanEquals,
        Action onGreaterThan,
        Action onGreaterThanEquals,
        Action onInCidrSet,
        Action onNotInCidrSet,
        Action onInPortSet,
        Action onNotInPortSet,
        Action onInSet,
        Action onNotInSet,
        Action<string> otherwise)
    {
        if (this == LessThan) onLessThan();
        else if (this == LessThanEquals) onLessThanEquals();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanEquals) onGreaterThanEquals();
        else if (this == InCidrSet) onInCidrSet();
        else if (this == NotInCidrSet) onNotInCidrSet();
        else if (this == InPortSet) onInPortSet();
        else if (this == NotInPortSet) onNotInPortSet();
        else if (this == InSet) onInSet();
        else if (this == NotInSet) onNotInSet();
        else otherwise(Value);
    }
}
