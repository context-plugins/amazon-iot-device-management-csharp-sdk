using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DomainType>))]
public sealed class DomainType : OpenStringEnum<DomainType>
{
    private DomainType(string value) : base(value)
    {
    }

    public static readonly DomainType Endpoint = new("ENDPOINT");

    public static readonly DomainType AwsManaged = new("AWS_MANAGED");

    public static readonly DomainType CustomerManaged = new("CUSTOMER_MANAGED");

    public TResult Match<TResult>(Func<TResult> onEndpoint,
        Func<TResult> onAwsManaged,
        Func<TResult> onCustomerManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Endpoint => onEndpoint(),
            _ when this == AwsManaged => onAwsManaged(),
            _ when this == CustomerManaged => onCustomerManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onEndpoint, Action onAwsManaged, Action onCustomerManaged, Action<string> otherwise)
    {
        if (this == Endpoint) onEndpoint();
        else if (this == AwsManaged) onAwsManaged();
        else if (this == CustomerManaged) onCustomerManaged();
        else otherwise(Value);
    }
}
