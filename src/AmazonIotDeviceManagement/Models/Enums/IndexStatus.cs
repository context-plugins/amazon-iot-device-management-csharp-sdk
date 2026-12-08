using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IndexStatus>))]
public sealed class IndexStatus : OpenStringEnum<IndexStatus>
{
    private IndexStatus(string value) : base(value)
    {
    }

    public static readonly IndexStatus Active = new("ACTIVE");

    public static readonly IndexStatus Building = new("BUILDING");

    public static readonly IndexStatus Rebuilding = new("REBUILDING");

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
