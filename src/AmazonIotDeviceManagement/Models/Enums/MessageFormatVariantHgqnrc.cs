using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// (Optional) The message format of the message to publish. Accepted values are "JSON" and "RAW". The default value of the attribute is "RAW". SNS uses this setting to determine if the payload should be parsed and relevant platform-specific bits of the payload should be extracted. To read more about SNS message formats, see &lt;a href="https://docs.aws.amazon.com/sns/latest/dg/json-formats.html"&gt;https://docs.aws.amazon.com/sns/latest/dg/json-formats.html&lt;/a&gt; refer to their official documentation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageFormatVariantHgqnrc>))]
public sealed class MessageFormatVariantHgqnrc : OpenStringEnum<MessageFormatVariantHgqnrc>
{
    private MessageFormatVariantHgqnrc(string value) : base(value)
    {
    }

    public static readonly MessageFormatVariantHgqnrc Raw = new("RAW");

    public static readonly MessageFormatVariantHgqnrc Json = new("JSON");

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
