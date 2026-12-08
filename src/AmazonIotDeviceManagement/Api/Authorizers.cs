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
using AmazonIotDeviceManagement.Requests.Authorizers;

namespace AmazonIotDeviceManagement.Api;

public sealed class Authorizers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Authorizers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management List Authorizers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAuthorizersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAuthorizersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the authorizers registered in your account.
    /// <para>
    /// Requires permission to access the ListAuthorizers action.
    /// </para>
    /// </remarks>
    public Task<ListAuthorizersResponse> ListAuthorizers(ListAuthorizersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizers/"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
                new Param("status", request.Status),
            ],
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
            JsonResponse.Create<ListAuthorizersResponse>(),
            ListAuthorizersError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
