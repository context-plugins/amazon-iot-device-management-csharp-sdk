using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// How often the scheduled audit occurs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditFrequencyScheduledAuditMetadata>))]
public sealed class AuditFrequencyScheduledAuditMetadata : OpenStringEnum<AuditFrequencyScheduledAuditMetadata>
{
    private AuditFrequencyScheduledAuditMetadata(string value) : base(value)
    {
    }

    public static readonly AuditFrequencyScheduledAuditMetadata Daily = new("DAILY");

    public static readonly AuditFrequencyScheduledAuditMetadata Weekly = new("WEEKLY");

    public static readonly AuditFrequencyScheduledAuditMetadata Biweekly = new("BIWEEKLY");

    public static readonly AuditFrequencyScheduledAuditMetadata Monthly = new("MONTHLY");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onBiweekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Biweekly => onBiweekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onWeekly, Action onBiweekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Biweekly) onBiweekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
