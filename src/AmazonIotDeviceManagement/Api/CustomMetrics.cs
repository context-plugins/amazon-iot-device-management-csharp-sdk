using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotDeviceManagement.Core;
using AmazonIotDeviceManagement.Core.Exceptions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Request;
using AmazonIotDeviceManagement.Core.Response;
using AmazonIotDeviceManagement.Errors;
using AmazonIotDeviceManagement.Models;
using AmazonIotDeviceManagement.Requests.CustomMetrics;

namespace AmazonIotDeviceManagement.Api;

public sealed class CustomMetrics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomMetrics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management List Custom Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCustomMetricsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists your Device Defender detect custom metrics.
    /// <para>
    /// Requires permission to access the ListCustomMetrics action.
    /// </para>
    /// </remarks>
    public Task<ListCustomMetricsResponse> ListCustomMetrics(ListCustomMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/custom-metrics"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [
                new HeaderParam("X-Amz-Content-Sha256", request.XAmzContentSha256),
                new HeaderParam("X-Amz-Date", request.XAmzDate),
                new HeaderParam("X-Amz-Algorithm", request.XAmzAlgorithm),
                new HeaderParam("X-Amz-Credential", request.XAmzCredential),
                new HeaderParam("X-Amz-Security-Token", request.XAmzSecurityToken),
                new HeaderParam("X-Amz-Signature", request.XAmzSignature),
                new HeaderParam("X-Amz-SignedHeaders", request.XAmzSignedHeaders),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomMetricsResponse>(),
            ListCustomMetricsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
