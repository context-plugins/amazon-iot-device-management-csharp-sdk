using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MessageFormat>))]
public sealed class MessageFormat : OpenStringEnum<MessageFormat>
{
    private MessageFormat(string value) : base(value)
    {
    }

    public static readonly MessageFormat Raw = new("RAW");

    public static readonly MessageFormat Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onRaw, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Raw => onRaw(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onRaw, Action onJson, Action<string> otherwise)
    {
        if (this == Raw) onRaw();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
