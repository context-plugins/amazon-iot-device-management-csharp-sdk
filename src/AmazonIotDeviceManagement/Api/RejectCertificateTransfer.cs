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
using AmazonIotDeviceManagement.Requests.RejectCertificateTransfer;

namespace AmazonIotDeviceManagement.Api;

public sealed class RejectCertificateTransfer
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RejectCertificateTransfer(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Reject Certificate Transfer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectCertificateTransferError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rejects a pending certificate transfer. After IoT rejects a certificate transfer, the certificate status changes from PENDING_TRANSFER to INACTIVE.
    /// <para>
    /// To check for pending certificate transfers, call ListCertificates to enumerate your certificates.
    /// </para>
    /// <para>
    /// This operation can only be called by the transfer destination. After it is called, the certificate will be returned to the source's account in the INACTIVE state.
    /// </para>
    /// <para>
    /// Requires permission to access the RejectCertificateTransfer action.
    /// </para>
    /// </remarks>
    public Task RejectCertificateTransferInvoke(RejectCertificateTransferOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reject-certificate-transfer/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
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
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            RejectCertificateTransferError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
