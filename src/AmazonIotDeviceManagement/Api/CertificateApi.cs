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
using AmazonIotDeviceManagement.Requests.CertificateApi;

namespace AmazonIotDeviceManagement.Api;

public sealed class CertificateApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CertificateApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Register Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a device certificate with IoT in the same certificate mode as the signing CA. If you have more than one CA certificate that has the same subject field, you must specify the CA certificate that was used to sign the device certificate being registered.
    /// <para>
    /// Requires permission to access the RegisterCertificate action.
    /// </para>
    /// </remarks>
    public Task<RegisterCertificateResponse> RegisterCertificate(RegisterCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate/register"),
            [],
            [new Param("setAsActive", request.SetAsActive)],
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
            JsonResponse.Create<RegisterCertificateResponse>(),
            RegisterCertificateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Register Certificate Without C a
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterCertificateWithoutCaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCertificateWithoutCaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Register a certificate that does not have a certificate authority (CA). For supported certificates, consult Certificate signing algorithms supported by IoT.
    /// </remarks>
    public Task<RegisterCertificateWithoutCaResponse> RegisterCertificateWithoutCa(RegisterCertificateWithoutCaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate/register-no-ca"),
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
            JsonResponse.Create<RegisterCertificateWithoutCaResponse>(),
            RegisterCertificateWithoutCaError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
