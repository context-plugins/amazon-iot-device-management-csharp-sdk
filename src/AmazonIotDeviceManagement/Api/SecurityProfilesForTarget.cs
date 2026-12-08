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
using AmazonIotDeviceManagement.Requests.SecurityProfilesForTarget;

namespace AmazonIotDeviceManagement.Api;

public sealed class SecurityProfilesForTarget
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SecurityProfilesForTarget(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management List Security Profiles for Target
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfilesForTargetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfilesForTargetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Device Defender security profiles attached to a target (thing group).
    /// <para>
    /// Requires permission to access the ListSecurityProfilesForTarget action.
    /// </para>
    /// </remarks>
    public Task<ListSecurityProfilesForTargetResponse> ListSecurityProfilesForTarget(ListSecurityProfilesForTargetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-for-target#securityProfileTargetArn"),
            [],
            [
                new Param("securityProfileTargetArn", request.SecurityProfileTargetArn),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("recursive", request.Recursive),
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
            JsonResponse.Create<ListSecurityProfilesForTargetResponse>(),
            ListSecurityProfilesForTargetError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
