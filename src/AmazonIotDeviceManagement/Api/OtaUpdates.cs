using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotDeviceManagement.Core;
using AmazonIotDeviceManagement.Core.Exceptions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Request;
using AmazonIotDeviceManagement.Core.Response;
using AmazonIotDeviceManagement.Errors;
using AmazonIotDeviceManagement.Models;
using AmazonIotDeviceManagement.Requests.OtaUpdates;

namespace AmazonIotDeviceManagement.Api;

public sealed class OtaUpdates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OtaUpdates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Create O T a Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOtaUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOtaUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an IoT OTA update on a target group of things or groups.
    /// <para>
    /// Requires permission to access the CreateOTAUpdate action.
    /// </para>
    /// </remarks>
    public Task<CreateOtaUpdateResponse> CreateOtaUpdate(CreateOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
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
            JsonResponse.Create<CreateOtaUpdateResponse>(),
            CreateOtaUpdateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Delete O T a Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOtaUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an OTA update.
    /// <para>
    /// Requires permission to access the DeleteOTAUpdate action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteOtaUpdate(DeleteOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [
                new Param("deleteStream", request.DeleteStream),
                new Param("forceDeleteAWSJob", request.ForceDeleteAwsJob),
            ],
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
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteOtaUpdateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Get O T a Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOtaUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOtaUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an OTA update.
    /// <para>
    /// Requires permission to access the GetOTAUpdate action.
    /// </para>
    /// </remarks>
    public Task<GetOtaUpdateResponse> GetOtaUpdate(GetOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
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
            JsonResponse.Create<GetOtaUpdateResponse>(),
            GetOtaUpdateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List O T a Updates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOtaUpdatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOtaUpdatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists OTA updates.
    /// <para>
    /// Requires permission to access the ListOTAUpdates action.
    /// </para>
    /// </remarks>
    public Task<ListOtaUpdatesResponse> ListOtaUpdates(ListOtaUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("otaUpdateStatus", request.OtaUpdateStatus),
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
            JsonResponse.Create<ListOtaUpdatesResponse>(),
            ListOtaUpdatesError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
