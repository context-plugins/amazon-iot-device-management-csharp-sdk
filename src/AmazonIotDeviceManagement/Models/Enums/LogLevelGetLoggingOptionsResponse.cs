using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The logging level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelGetLoggingOptionsResponse>))]
public sealed class LogLevelGetLoggingOptionsResponse : OpenStringEnum<LogLevelGetLoggingOptionsResponse>
{
    private LogLevelGetLoggingOptionsResponse(string value) : base(value)
    {
    }

    public static readonly LogLevelGetLoggingOptionsResponse Debug = new("DEBUG");

    public static readonly LogLevelGetLoggingOptionsResponse Info = new("INFO");

    public static readonly LogLevelGetLoggingOptionsResponse Error = new("ERROR");

    public static readonly LogLevelGetLoggingOptionsResponse Warn = new("WARN");

    public static readonly LogLevelGetLoggingOptionsResponse Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onDebug,
        Func<TResult> onInfo,
        Func<TResult> onError,
        Func<TResult> onWarn,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Debug => onDebug(),
            _ when this == Info => onInfo(),
            _ when this == Error => onError(),
            _ when this == Warn => onWarn(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDebug,
        Action onInfo,
        Action onError,
        Action onWarn,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Debug) onDebug();
        else if (this == Info) onInfo();
        else if (this == Error) onError();
        else if (this == Warn) onWarn();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
