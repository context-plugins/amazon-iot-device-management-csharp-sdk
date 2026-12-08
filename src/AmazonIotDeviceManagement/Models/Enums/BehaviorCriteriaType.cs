using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BehaviorCriteriaType>))]
public sealed class BehaviorCriteriaType : OpenStringEnum<BehaviorCriteriaType>
{
    private BehaviorCriteriaType(string value) : base(value)
    {
    }

    public static readonly BehaviorCriteriaType Static = new("STATIC");

    public static readonly BehaviorCriteriaType Statistical = new("STATISTICAL");

    public static readonly BehaviorCriteriaType MachineLearning = new("MACHINE_LEARNING");

    public TResult Match<TResult>(Func<TResult> onStatic,
        Func<TResult> onStatistical,
        Func<TResult> onMachineLearning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Statistical => onStatistical(),
            _ when this == MachineLearning => onMachineLearning(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onStatistical, Action onMachineLearning, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Statistical) onStatistical();
        else if (this == MachineLearning) onMachineLearning();
        else otherwise(Value);
    }
}
