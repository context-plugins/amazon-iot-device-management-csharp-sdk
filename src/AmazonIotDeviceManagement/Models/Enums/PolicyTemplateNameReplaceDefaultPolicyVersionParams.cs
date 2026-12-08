using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The name of the template to be applied. The only supported value is &lt;code&gt;BLANK_POLICY&lt;/code&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyTemplateNameReplaceDefaultPolicyVersionParams>))]
public sealed class PolicyTemplateNameReplaceDefaultPolicyVersionParams : OpenStringEnum<PolicyTemplateNameReplaceDefaultPolicyVersionParams>
{
    private PolicyTemplateNameReplaceDefaultPolicyVersionParams(string value) : base(value)
    {
    }

    public static readonly PolicyTemplateNameReplaceDefaultPolicyVersionParams BlankPolicy = new("BLANK_POLICY");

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
