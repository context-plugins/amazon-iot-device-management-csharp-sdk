using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type of audit: "ON_DEMAND_AUDIT_TASK" or "SCHEDULED_AUDIT_TASK".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuditTaskTypeDescribeAuditTaskResponse>))]
public sealed class AuditTaskTypeDescribeAuditTaskResponse : OpenStringEnum<AuditTaskTypeDescribeAuditTaskResponse>
{
    private AuditTaskTypeDescribeAuditTaskResponse(string value) : base(value)
    {
    }

    public static readonly AuditTaskTypeDescribeAuditTaskResponse OnDemandAuditTask = new("ON_DEMAND_AUDIT_TASK");

    public static readonly AuditTaskTypeDescribeAuditTaskResponse ScheduledAuditTask = new("SCHEDULED_AUDIT_TASK");

    public TResult Match<TResult>(Func<TResult> onOnDemandAuditTask,
        Func<TResult> onScheduledAuditTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemandAuditTask => onOnDemandAuditTask(),
            _ when this == ScheduledAuditTask => onScheduledAuditTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemandAuditTask, Action onScheduledAuditTask, Action<string> otherwise)
    {
        if (this == OnDemandAuditTask) onOnDemandAuditTask();
        else if (this == ScheduledAuditTask) onScheduledAuditTask();
        else otherwise(Value);
    }
}
