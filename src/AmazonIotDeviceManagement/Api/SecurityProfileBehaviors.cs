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
using AmazonIotDeviceManagement.Requests.SecurityProfileBehaviors;

namespace AmazonIotDeviceManagement.Api;

public sealed class SecurityProfileBehaviors
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SecurityProfileBehaviors(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Validate Security Profile Behaviors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ValidateSecurityProfileBehaviorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ValidateSecurityProfileBehaviorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Validates a Device Defender security profile behaviors specification.
    /// <para>
    /// Requires permission to access the ValidateSecurityProfileBehaviors action.
    /// </para>
    /// </remarks>
    public Task<ValidateSecurityProfileBehaviorsResponse> ValidateSecurityProfileBehaviors(ValidateSecurityProfileBehaviorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profile-behaviors/validate"),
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
            JsonResponse.Create<ValidateSecurityProfileBehaviorsResponse>(),
            ValidateSecurityProfileBehaviorsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
