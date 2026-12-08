using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PolicyTemplateName>))]
public sealed class PolicyTemplateName : OpenStringEnum<PolicyTemplateName>
{
    private PolicyTemplateName(string value) : base(value)
    {
    }

    public static readonly PolicyTemplateName BlankPolicy = new("BLANK_POLICY");

    public TResult Match<TResult>(Func<TResult> onBlankPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BlankPolicy => onBlankPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlankPolicy, Action<string> otherwise)
    {
        if (this == BlankPolicy) onBlankPolicy();
        else otherwise(Value);
    }
}
