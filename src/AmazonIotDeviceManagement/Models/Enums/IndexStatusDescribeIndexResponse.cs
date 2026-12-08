using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The index status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexStatusDescribeIndexResponse>))]
public sealed class IndexStatusDescribeIndexResponse : OpenStringEnum<IndexStatusDescribeIndexResponse>
{
    private IndexStatusDescribeIndexResponse(string value) : base(value)
    {
    }

    public static readonly IndexStatusDescribeIndexResponse Active = new("ACTIVE");

    public static readonly IndexStatusDescribeIndexResponse Building = new("BUILDING");

    public static readonly IndexStatusDescribeIndexResponse Rebuilding = new("REBUILDING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onBuilding,
        Func<TResult> onRebuilding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Building => onBuilding(),
            _ when this == Rebuilding => onRebuilding(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onBuilding, Action onRebuilding, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Building) onBuilding();
        else if (this == Rebuilding) onRebuilding();
        else otherwise(Value);
    }
}
