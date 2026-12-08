using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Region>))]
public sealed class Region : OpenStringEnum<Region>
{
    private Region(string value) : base(value)
    {
    }

    public static readonly Region UsEast1 = new("us-east-1");

    public static readonly Region UsEast2 = new("us-east-2");

    public static readonly Region UsWest1 = new("us-west-1");

    public static readonly Region UsWest2 = new("us-west-2");

    public static readonly Region UsGovWest1 = new("us-gov-west-1");

    public static readonly Region UsGovEast1 = new("us-gov-east-1");

    public static readonly Region CaCentral1 = new("ca-central-1");

    public static readonly Region EuNorth1 = new("eu-north-1");

    public static readonly Region EuWest1 = new("eu-west-1");

    public static readonly Region EuWest2 = new("eu-west-2");

    public static readonly Region EuWest3 = new("eu-west-3");

    public static readonly Region EuCentral1 = new("eu-central-1");

    public static readonly Region EuSouth1 = new("eu-south-1");

    public static readonly Region AfSouth1 = new("af-south-1");

    public static readonly Region ApNortheast1 = new("ap-northeast-1");

    public static readonly Region ApNortheast2 = new("ap-northeast-2");

    public static readonly Region ApNortheast3 = new("ap-northeast-3");

    public static readonly Region ApSoutheast1 = new("ap-southeast-1");

    public static readonly Region ApSoutheast2 = new("ap-southeast-2");

    public static readonly Region ApEast1 = new("ap-east-1");

    public static readonly Region ApSouth1 = new("ap-south-1");

    public static readonly Region SaEast1 = new("sa-east-1");

    public static readonly Region MeSouth1 = new("me-south-1");

    public TResult Match<TResult>(Func<TResult> onUsEast1,
        Func<TResult> onUsEast2,
        Func<TResult> onUsWest1,
        Func<TResult> onUsWest2,
        Func<TResult> onUsGovWest1,
        Func<TResult> onUsGovEast1,
        Func<TResult> onCaCentral1,
        Func<TResult> onEuNorth1,
        Func<TResult> onEuWest1,
        Func<TResult> onEuWest2,
        Func<TResult> onEuWest3,
        Func<TResult> onEuCentral1,
        Func<TResult> onEuSouth1,
        Func<TResult> onAfSouth1,
        Func<TResult> onApNortheast1,
        Func<TResult> onApNortheast2,
        Func<TResult> onApNortheast3,
        Func<TResult> onApSoutheast1,
        Func<TResult> onApSoutheast2,
        Func<TResult> onApEast1,
        Func<TResult> onApSouth1,
        Func<TResult> onSaEast1,
        Func<TResult> onMeSouth1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UsEast1 => onUsEast1(),
            _ when this == UsEast2 => onUsEast2(),
            _ when this == UsWest1 => onUsWest1(),
            _ when this == UsWest2 => onUsWest2(),
            _ when this == UsGovWest1 => onUsGovWest1(),
            _ when this == UsGovEast1 => onUsGovEast1(),
            _ when this == CaCentral1 => onCaCentral1(),
            _ when this == EuNorth1 => onEuNorth1(),
            _ when this == EuWest1 => onEuWest1(),
            _ when this == EuWest2 => onEuWest2(),
            _ when this == EuWest3 => onEuWest3(),
            _ when this == EuCentral1 => onEuCentral1(),
            _ when this == EuSouth1 => onEuSouth1(),
            _ when this == AfSouth1 => onAfSouth1(),
            _ when this == ApNortheast1 => onApNortheast1(),
            _ when this == ApNortheast2 => onApNortheast2(),
            _ when this == ApNortheast3 => onApNortheast3(),
            _ when this == ApSoutheast1 => onApSoutheast1(),
            _ when this == ApSoutheast2 => onApSoutheast2(),
            _ when this == ApEast1 => onApEast1(),
            _ when this == ApSouth1 => onApSouth1(),
            _ when this == SaEast1 => onSaEast1(),
            _ when this == MeSouth1 => onMeSouth1(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsEast1,
        Action onUsEast2,
        Action onUsWest1,
        Action onUsWest2,
        Action onUsGovWest1,
        Action onUsGovEast1,
        Action onCaCentral1,
        Action onEuNorth1,
        Action onEuWest1,
        Action onEuWest2,
        Action onEuWest3,
        Action onEuCentral1,
        Action onEuSouth1,
        Action onAfSouth1,
        Action onApNortheast1,
        Action onApNortheast2,
        Action onApNortheast3,
        Action onApSoutheast1,
        Action onApSoutheast2,
        Action onApEast1,
        Action onApSouth1,
        Action onSaEast1,
        Action onMeSouth1,
        Action<string> otherwise)
    {
        if (this == UsEast1) onUsEast1();
        else if (this == UsEast2) onUsEast2();
        else if (this == UsWest1) onUsWest1();
        else if (this == UsWest2) onUsWest2();
        else if (this == UsGovWest1) onUsGovWest1();
        else if (this == UsGovEast1) onUsGovEast1();
        else if (this == CaCentral1) onCaCentral1();
        else if (this == EuNorth1) onEuNorth1();
        else if (this == EuWest1) onEuWest1();
        else if (this == EuWest2) onEuWest2();
        else if (this == EuWest3) onEuWest3();
        else if (this == EuCentral1) onEuCentral1();
        else if (this == EuSouth1) onEuSouth1();
        else if (this == AfSouth1) onAfSouth1();
        else if (this == ApNortheast1) onApNortheast1();
        else if (this == ApNortheast2) onApNortheast2();
        else if (this == ApNortheast3) onApNortheast3();
        else if (this == ApSoutheast1) onApSoutheast1();
        else if (this == ApSoutheast2) onApSoutheast2();
        else if (this == ApEast1) onApEast1();
        else if (this == ApSouth1) onApSouth1();
        else if (this == SaEast1) onSaEast1();
        else if (this == MeSouth1) onMeSouth1();
        else otherwise(Value);
    }
}
