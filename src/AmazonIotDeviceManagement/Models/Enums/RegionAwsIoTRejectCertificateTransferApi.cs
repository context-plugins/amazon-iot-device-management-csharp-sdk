using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RegionAwsIoTRejectCertificateTransferApi>))]
public sealed class RegionAwsIoTRejectCertificateTransferApi : OpenStringEnum<RegionAwsIoTRejectCertificateTransferApi>
{
    private RegionAwsIoTRejectCertificateTransferApi(string value) : base(value)
    {
    }

    public static readonly RegionAwsIoTRejectCertificateTransferApi CnNorth1 = new("cn-north-1");

    public static readonly RegionAwsIoTRejectCertificateTransferApi CnNorthwest1 = new("cn-northwest-1");

    public TResult Match<TResult>(Func<TResult> onCnNorth1,
        Func<TResult> onCnNorthwest1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CnNorth1 => onCnNorth1(),
            _ when this == CnNorthwest1 => onCnNorthwest1(),
            _ => otherwise(Value)
        };

    public void Match(Action onCnNorth1, Action onCnNorthwest1, Action<string> otherwise)
    {
        if (this == CnNorth1) onCnNorth1();
        else if (this == CnNorthwest1) onCnNorthwest1();
        else otherwise(Value);
    }
}
