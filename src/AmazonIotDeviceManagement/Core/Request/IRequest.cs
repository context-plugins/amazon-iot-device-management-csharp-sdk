using System.Net.Http;

namespace AmazonIotDeviceManagement.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
