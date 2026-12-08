using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt; The type of the custom metric. &lt;/p&gt; &lt;important&gt; &lt;p&gt;The type &lt;code&gt;number&lt;/code&gt; only takes a single metric value as an input, but while submitting the metrics value in the DeviceMetrics report, it must be passed as an array with a single value.&lt;/p&gt; &lt;/important&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomMetricTypeVariantOqswtb>))]
public sealed class CustomMetricTypeVariantOqswtb : OpenStringEnum<CustomMetricTypeVariantOqswtb>
{
    private CustomMetricTypeVariantOqswtb(string value) : base(value)
    {
    }

    public static readonly CustomMetricTypeVariantOqswtb StringList = new("string-list");

    public static readonly CustomMetricTypeVariantOqswtb IpAddressList = new("ip-address-list");

    public static readonly CustomMetricTypeVariantOqswtb NumberList = new("number-list");

    public static readonly CustomMetricTypeVariantOqswtb Number = new("number");

    public TResult Match<TResult>(Func<TResult> onStringList,
        Func<TResult> onIpAddressList,
        Func<TResult> onNumberList,
        Func<TResult> onNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StringList => onStringList(),
            _ when this == IpAddressList => onIpAddressList(),
            _ when this == NumberList => onNumberList(),
            _ when this == Number => onNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onStringList,
        Action onIpAddressList,
        Action onNumberList,
        Action onNumber,
        Action<string> otherwise)
    {
        if (this == StringList) onStringList();
        else if (this == IpAddressList) onIpAddressList();
        else if (this == NumberList) onNumberList();
        else if (this == Number) onNumber();
        else otherwise(Value);
    }
}
