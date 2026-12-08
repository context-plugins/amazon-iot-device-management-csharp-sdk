using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The logging level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelLogTargetConfiguration>))]
public sealed class LogLevelLogTargetConfiguration : OpenStringEnum<LogLevelLogTargetConfiguration>
{
    private LogLevelLogTargetConfiguration(string value) : base(value)
    {
    }

    public static readonly LogLevelLogTargetConfiguration Debug = new("DEBUG");

    public static readonly LogLevelLogTargetConfiguration Info = new("INFO");

    public static readonly LogLevelLogTargetConfiguration Error = new("ERROR");

    public static readonly LogLevelLogTargetConfiguration Warn = new("WARN");

    public static readonly LogLevelLogTargetConfiguration Disabled = new("DISABLED");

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
