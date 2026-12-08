using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The verification state of the violation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationStateAwsIoTViolationsApi>))]
public sealed class VerificationStateAwsIoTViolationsApi : OpenStringEnum<VerificationStateAwsIoTViolationsApi>
{
    private VerificationStateAwsIoTViolationsApi(string value) : base(value)
    {
    }

    public static readonly VerificationStateAwsIoTViolationsApi FalsePositive = new("FALSE_POSITIVE");

    public static readonly VerificationStateAwsIoTViolationsApi BenignPositive = new("BENIGN_POSITIVE");

    public static readonly VerificationStateAwsIoTViolationsApi TruePositive = new("TRUE_POSITIVE");

    public static readonly VerificationStateAwsIoTViolationsApi Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onFalsePositive,
        Func<TResult> onBenignPositive,
        Func<TResult> onTruePositive,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FalsePositive => onFalsePositive(),
            _ when this == BenignPositive => onBenignPositive(),
            _ when this == TruePositive => onTruePositive(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onFalsePositive,
        Action onBenignPositive,
        Action onTruePositive,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == FalsePositive) onFalsePositive();
        else if (this == BenignPositive) onBenignPositive();
        else if (this == TruePositive) onTruePositive();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
