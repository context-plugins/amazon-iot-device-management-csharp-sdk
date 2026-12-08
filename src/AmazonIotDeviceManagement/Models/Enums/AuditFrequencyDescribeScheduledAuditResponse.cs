using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// How often the scheduled audit takes place, either one of &lt;code&gt;DAILY&lt;/code&gt;, &lt;code&gt;WEEKLY&lt;/code&gt;, &lt;code&gt;BIWEEKLY&lt;/code&gt;, or &lt;code&gt;MONTHLY&lt;/code&gt;. The start time of each audit is determined by the system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditFrequencyDescribeScheduledAuditResponse>))]
public sealed class AuditFrequencyDescribeScheduledAuditResponse : OpenStringEnum<AuditFrequencyDescribeScheduledAuditResponse>
{
    private AuditFrequencyDescribeScheduledAuditResponse(string value) : base(value)
    {
    }

    public static readonly AuditFrequencyDescribeScheduledAuditResponse Daily = new("DAILY");

    public static readonly AuditFrequencyDescribeScheduledAuditResponse Weekly = new("WEEKLY");

    public static readonly AuditFrequencyDescribeScheduledAuditResponse Biweekly = new("BIWEEKLY");

    public static readonly AuditFrequencyDescribeScheduledAuditResponse Monthly = new("MONTHLY");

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
