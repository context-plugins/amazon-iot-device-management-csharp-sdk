using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Models.Enums;

namespace AmazonIotDeviceManagement.Servers;

public class QuaternaryOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("region", Production.Region)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://iot.{region}.amazonaws.com.cn";
        public RegionAwsIoTAcceptCertificateTransferApi Region { get; set; } = RegionAwsIoTAcceptCertificateTransferApi.CnNorth1;
    }
}
