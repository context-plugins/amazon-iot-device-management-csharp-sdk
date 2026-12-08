using System;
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
using AmazonIotDeviceManagement.Requests.LoggingOptionsApi;

namespace AmazonIotDeviceManagement.Api;

public sealed class LoggingOptionsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LoggingOptionsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Get Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLoggingOptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLoggingOptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the logging options.
    /// <para>
    /// NOTE: use of this command is not recommended. Use GetV2LoggingOptions instead.
    /// </para>
    /// <para>
    /// Requires permission to access the GetLoggingOptions action.
    /// </para>
    /// </remarks>
    public Task<GetLoggingOptionsResponse> GetLoggingOptions(GetLoggingOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/loggingOptions"),
            [],
            [],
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
            JsonResponse.Create<GetLoggingOptionsResponse>(),
            GetLoggingOptionsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Set Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetLoggingOptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the logging options.
    /// <para>
    /// NOTE: use of this command is not recommended. Use SetV2LoggingOptions instead.
    /// </para>
    /// <para>
    /// Requires permission to access the SetLoggingOptions action.
    /// </para>
    /// </remarks>
    public Task SetLoggingOptions(SetLoggingOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/loggingOptions"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Content-Sha256", request.XAmzContentSha256),
                new HeaderParam("X-Amz-Date", request.XAmzDate),
                new HeaderParam("X-Amz-Algorithm", request.XAmzAlgorithm),
                new HeaderParam("X-Amz-Credential", request.XAmzCredential),
                new HeaderParam("X-Amz-Security-Token", request.XAmzSecurityToken),
                new HeaderParam("X-Amz-Signature", request.XAmzSignature),
                new HeaderParam("X-Amz-SignedHeaders", request.XAmzSignedHeaders),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            SetLoggingOptionsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
