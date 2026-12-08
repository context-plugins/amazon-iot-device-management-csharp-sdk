using AmazonIotDeviceManagement.Servers;

namespace AmazonIotDeviceManagement;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
    public QuaternaryOptions Quaternary { get; set; } = new();
}
