using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the behavior model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelStatusBehaviorModelTrainingSummary>))]
public sealed class ModelStatusBehaviorModelTrainingSummary : OpenStringEnum<ModelStatusBehaviorModelTrainingSummary>
{
    private ModelStatusBehaviorModelTrainingSummary(string value) : base(value)
    {
    }

    public static readonly ModelStatusBehaviorModelTrainingSummary PendingBuild = new("PENDING_BUILD");

    public static readonly ModelStatusBehaviorModelTrainingSummary Active = new("ACTIVE");

    public static readonly ModelStatusBehaviorModelTrainingSummary Expired = new("EXPIRED");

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
