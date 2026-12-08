using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ModelStatus>))]
public sealed class ModelStatus : OpenStringEnum<ModelStatus>
{
    private ModelStatus(string value) : base(value)
    {
    }

    public static readonly ModelStatus PendingBuild = new("PENDING_BUILD");

    public static readonly ModelStatus Active = new("ACTIVE");

    public static readonly ModelStatus Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onPendingBuild,
        Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingBuild => onPendingBuild(),
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingBuild, Action onActive, Action onExpired, Action<string> otherwise)
    {
        if (this == PendingBuild) onPendingBuild();
        else if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
