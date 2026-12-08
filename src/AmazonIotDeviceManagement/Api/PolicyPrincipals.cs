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
using AmazonIotDeviceManagement.Requests.PolicyPrincipals;

namespace AmazonIotDeviceManagement.Api;

public sealed class PolicyPrincipals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PolicyPrincipals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management List Policy Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyPrincipalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyPrincipalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the principals associated with the specified policy.
    /// <para>
    /// Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListTargetsForPolicy instead.
    /// </para>
    /// <para>
    /// Requires permission to access the ListPolicyPrincipals action.
    /// </para>
    /// </remarks>
    public Task<ListPolicyPrincipalsResponse> ListPolicyPrincipals(ListPolicyPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy-principals#x-amzn-iot-policy"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [
                new HeaderParam("x-amzn-iot-policy", request.XAmznIotPolicy),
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
            JsonResponse.Create<ListPolicyPrincipalsResponse>(),
            ListPolicyPrincipalsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
