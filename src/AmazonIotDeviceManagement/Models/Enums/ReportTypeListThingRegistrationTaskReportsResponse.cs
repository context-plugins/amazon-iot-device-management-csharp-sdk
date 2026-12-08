using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type of task report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportTypeListThingRegistrationTaskReportsResponse>))]
public sealed class ReportTypeListThingRegistrationTaskReportsResponse : OpenStringEnum<ReportTypeListThingRegistrationTaskReportsResponse>
{
    private ReportTypeListThingRegistrationTaskReportsResponse(string value) : base(value)
    {
    }

    public static readonly ReportTypeListThingRegistrationTaskReportsResponse Errors = new("ERRORS");

    public static readonly ReportTypeListThingRegistrationTaskReportsResponse Results = new("RESULTS");

    public TResult Match<TResult>(Func<TResult> onErrors, Func<TResult> onResults, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Errors => onErrors(),
            _ when this == Results => onResults(),
            _ => otherwise(Value)
        };

    public void Match(Action onErrors, Action onResults, Action<string> otherwise)
    {
        if (this == Errors) onErrors();
        else if (this == Results) onResults();
        else otherwise(Value);
    }
}
