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
using AmazonIotDeviceManagement.Requests.TransferCertificate;

namespace AmazonIotDeviceManagement.Api;

public sealed class TransferCertificate
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TransferCertificate(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Transfer Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TransferCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TransferCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Transfers the specified certificate to the specified Amazon Web Services account.
    /// <para>
    /// Requires permission to access the TransferCertificate action.
    /// </para>
    /// <para>
    /// You can cancel the transfer until it is acknowledged by the recipient.
    /// </para>
    /// <para>
    /// No notification is sent to the transfer destination's account. It is up to the caller to notify the transfer target.
    /// </para>
    /// <para>
    /// The certificate being transferred must not be in the ACTIVE state. You can use the UpdateCertificate action to deactivate it.
    /// </para>
    /// <para>
    /// The certificate must not have any policies attached to it. You can use the DetachPolicy action to detach them.
    /// </para>
    /// </remarks>
    public Task<TransferCertificateResponse> TransferCertificateInvoke(TransferCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/transfer-certificate/{certificateId}#targetAwsAccount"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [new Param("targetAwsAccount", request.TargetAwsAccount)],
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
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TransferCertificateResponse>(),
            TransferCertificateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
