using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The default log level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelGetV2LoggingOptionsResponse>))]
public sealed class LogLevelGetV2LoggingOptionsResponse : OpenStringEnum<LogLevelGetV2LoggingOptionsResponse>
{
    private LogLevelGetV2LoggingOptionsResponse(string value) : base(value)
    {
    }

    public static readonly LogLevelGetV2LoggingOptionsResponse Debug = new("DEBUG");

    public static readonly LogLevelGetV2LoggingOptionsResponse Info = new("INFO");

    public static readonly LogLevelGetV2LoggingOptionsResponse Error = new("ERROR");

    public static readonly LogLevelGetV2LoggingOptionsResponse Warn = new("WARN");

    public static readonly LogLevelGetV2LoggingOptionsResponse Disabled = new("DISABLED");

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
