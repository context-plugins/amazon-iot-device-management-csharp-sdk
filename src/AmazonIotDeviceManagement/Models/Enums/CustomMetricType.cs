using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CustomMetricType>))]
public sealed class CustomMetricType : OpenStringEnum<CustomMetricType>
{
    private CustomMetricType(string value) : base(value)
    {
    }

    public static readonly CustomMetricType StringList = new("string-list");

    public static readonly CustomMetricType IpAddressList = new("ip-address-list");

    public static readonly CustomMetricType NumberList = new("number-list");

    public static readonly CustomMetricType Number = new("number");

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
