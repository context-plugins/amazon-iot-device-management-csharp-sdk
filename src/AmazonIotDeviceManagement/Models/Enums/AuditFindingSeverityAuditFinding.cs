using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The severity of the result (finding).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditFindingSeverityAuditFinding>))]
public sealed class AuditFindingSeverityAuditFinding : OpenStringEnum<AuditFindingSeverityAuditFinding>
{
    private AuditFindingSeverityAuditFinding(string value) : base(value)
    {
    }

    public static readonly AuditFindingSeverityAuditFinding Critical = new("CRITICAL");

    public static readonly AuditFindingSeverityAuditFinding High = new("HIGH");

    public static readonly AuditFindingSeverityAuditFinding Medium = new("MEDIUM");

    public static readonly AuditFindingSeverityAuditFinding Low = new("LOW");

    public TResult Match<TResult>(Func<TResult> onCritical,
        Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Critical => onCritical(),
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onCritical, Action onHigh, Action onMedium, Action onLow, Action<string> otherwise)
    {
        if (this == Critical) onCritical();
        else if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
