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
using AmazonIotDeviceManagement.Requests.ActiveViolations;

namespace AmazonIotDeviceManagement.Api;

public sealed class ActiveViolations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ActiveViolations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management List Active Violations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListActiveViolationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListActiveViolationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the active violations for a given Device Defender security profile.
    /// <para>
    /// Requires permission to access the ListActiveViolations action.
    /// </para>
    /// </remarks>
    public Task<ListActiveViolationsResponse> ListActiveViolations(ListActiveViolationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/active-violations"),
            [],
            [
                new Param("thingName", request.ThingName),
                new Param("securityProfileName", request.SecurityProfileName),
                new Param("behaviorCriteriaType", request.BehaviorCriteriaType),
                new Param("listSuppressedAlerts", request.ListSuppressedAlerts),
                new Param("verificationState", request.VerificationState),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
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
            JsonResponse.Create<ListActiveViolationsResponse>(),
            ListActiveViolationsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
