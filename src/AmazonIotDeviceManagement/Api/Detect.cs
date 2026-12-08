using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotDeviceManagement.Core;
using AmazonIotDeviceManagement.Core.Exceptions;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;
using AmazonIotDeviceManagement.Core.Request;
using AmazonIotDeviceManagement.Core.Response;
using AmazonIotDeviceManagement.Errors;
using AmazonIotDeviceManagement.Models;
using AmazonIotDeviceManagement.Requests.Detect;

namespace AmazonIotDeviceManagement.Api;

public sealed class Detect
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Detect(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Cancel Detect Mitigation Actions Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelDetectMitigationActionsTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a Device Defender ML Detect mitigation action.
    /// <para>
    /// Requires permission to access the CancelDetectMitigationActionsTask action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CancelDetectMitigationActionsTask(CancelDetectMitigationActionsTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detect/mitigationactions/tasks/{taskId}/cancel"),
            [new TemplateParam("taskId", request.TaskId)],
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
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelDetectMitigationActionsTaskError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Describe Detect Mitigation Actions Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDetectMitigationActionsTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDetectMitigationActionsTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a Device Defender ML Detect mitigation action.
    /// <para>
    /// Requires permission to access the DescribeDetectMitigationActionsTask action.
    /// </para>
    /// </remarks>
    public Task<DescribeDetectMitigationActionsTaskResponse> DescribeDetectMitigationActionsTask(DescribeDetectMitigationActionsTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detect/mitigationactions/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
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
            JsonResponse.Create<DescribeDetectMitigationActionsTaskResponse>(),
            DescribeDetectMitigationActionsTaskError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List Detect Mitigation Actions Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDetectMitigationActionsExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDetectMitigationActionsExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists mitigation actions executions for a Device Defender ML Detect Security Profile.
    /// <para>
    /// Requires permission to access the ListDetectMitigationActionsExecutions action.
    /// </para>
    /// </remarks>
    public Task<ListDetectMitigationActionsExecutionsResponse> ListDetectMitigationActionsExecutions(ListDetectMitigationActionsExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detect/mitigationactions/executions"),
            [],
            [
                new Param("taskId", request.TaskId),
                new Param("violationId", request.ViolationId),
                new Param("thingName", request.ThingName),
                new Param("startTime", request.StartTime?.ToIso8601()),
                new Param("endTime", request.EndTime?.ToIso8601()),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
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
            JsonResponse.Create<ListDetectMitigationActionsExecutionsResponse>(),
            ListDetectMitigationActionsExecutionsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List Detect Mitigation Actions Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDetectMitigationActionsTasksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDetectMitigationActionsTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Device Defender ML Detect mitigation actions tasks.
    /// <para>
    /// Requires permission to access the ListDetectMitigationActionsTasks action.
    /// </para>
    /// </remarks>
    public Task<ListDetectMitigationActionsTasksResponse> ListDetectMitigationActionsTasks(ListDetectMitigationActionsTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detect/mitigationactions/tasks#startTime&endTime"),
            [],
            [
                new Param("startTime", request.StartTime.ToIso8601()),
                new Param("endTime", request.EndTime.ToIso8601()),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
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
            JsonResponse.Create<ListDetectMitigationActionsTasksResponse>(),
            ListDetectMitigationActionsTasksError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Start Detect Mitigation Actions Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartDetectMitigationActionsTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDetectMitigationActionsTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a Device Defender ML Detect mitigation actions task.
    /// <para>
    /// Requires permission to access the StartDetectMitigationActionsTask action.
    /// </para>
    /// </remarks>
    public Task<StartDetectMitigationActionsTaskResponse> StartDetectMitigationActionsTask(StartDetectMitigationActionsTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/detect/mitigationactions/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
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
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDetectMitigationActionsTaskResponse>(),
            StartDetectMitigationActionsTaskError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
