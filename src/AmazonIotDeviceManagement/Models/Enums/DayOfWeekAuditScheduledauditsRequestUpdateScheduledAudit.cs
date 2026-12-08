using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The day of the week on which the scheduled audit takes place. This can be one of &lt;code&gt;SUN&lt;/code&gt;, &lt;code&gt;MON&lt;/code&gt;, &lt;code&gt;TUE&lt;/code&gt;, &lt;code&gt;WED&lt;/code&gt;, &lt;code&gt;THU&lt;/code&gt;, &lt;code&gt;FRI&lt;/code&gt;, or &lt;code&gt;SAT&lt;/code&gt;. This field is required if the "frequency" parameter is set to &lt;code&gt;WEEKLY&lt;/code&gt; or &lt;code&gt;BIWEEKLY&lt;/code&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit>))]
public sealed class DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit : OpenStringEnum<DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit>
{
    private DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit(string value) : base(value)
    {
    }

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Sun = new("SUN");

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Mon = new("MON");

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Tue = new("TUE");

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Wed = new("WED");

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Thu = new("THU");

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Fri = new("FRI");

    public static readonly DayOfWeekAuditScheduledauditsRequestUpdateScheduledAudit Sat = new("SAT");

    public TResult Match<TResult>(Func<TResult> onSun,
        Func<TResult> onMon,
        Func<TResult> onTue,
        Func<TResult> onWed,
        Func<TResult> onThu,
        Func<TResult> onFri,
        Func<TResult> onSat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sun => onSun(),
            _ when this == Mon => onMon(),
            _ when this == Tue => onTue(),
            _ when this == Wed => onWed(),
            _ when this == Thu => onThu(),
            _ when this == Fri => onFri(),
            _ when this == Sat => onSat(),
            _ => otherwise(Value)
        };

    public void Match(Action onSun,
        Action onMon,
        Action onTue,
        Action onWed,
        Action onThu,
        Action onFri,
        Action onSat,
        Action<string> otherwise)
    {
        if (this == Sun) onSun();
        else if (this == Mon) onMon();
        else if (this == Tue) onTue();
        else if (this == Wed) onWed();
        else if (this == Thu) onThu();
        else if (this == Fri) onFri();
        else if (this == Sat) onSat();
        else otherwise(Value);
    }
}
