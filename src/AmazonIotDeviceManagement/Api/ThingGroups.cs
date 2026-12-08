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
using AmazonIotDeviceManagement.Requests.ThingGroups;

namespace AmazonIotDeviceManagement.Api;

public sealed class ThingGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ThingGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Add Thing to Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddThingToThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a thing to a thing group.
    /// <para>
    /// Requires permission to access the AddThingToThingGroup action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddThingToThingGroup(AddThingToThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/addThingToThingGroup"),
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
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddThingToThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Create Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a thing group.
    /// <para>
    /// This is a control plane operation. See Authorization for information about authorizing control plane actions.
    /// </para>
    /// <para>
    /// Requires permission to access the CreateThingGroup action.
    /// </para>
    /// </remarks>
    public Task<CreateThingGroupResponse> CreateThingGroup(CreateThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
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
            JsonResponse.Create<CreateThingGroupResponse>(),
            CreateThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Delete Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a thing group.
    /// <para>
    /// Requires permission to access the DeleteThingGroup action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteThingGroup(DeleteThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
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
            DeleteThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Describe Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describe a thing group.
    /// <para>
    /// Requires permission to access the DescribeThingGroup action.
    /// </para>
    /// </remarks>
    public Task<DescribeThingGroupResponse> DescribeThingGroup(DescribeThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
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
            JsonResponse.Create<DescribeThingGroupResponse>(),
            DescribeThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List Thing Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the thing groups in your account.
    /// <para>
    /// Requires permission to access the ListThingGroups action.
    /// </para>
    /// </remarks>
    public Task<ListThingGroupsResponse> ListThingGroups(ListThingGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("parentGroup", request.ParentGroup),
                new Param("namePrefixFilter", request.NamePrefixFilter),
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
            JsonResponse.Create<ListThingGroupsResponse>(),
            ListThingGroupsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List Things in Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingsInThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingsInThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things in the specified group.
    /// <para>
    /// Requires permission to access the ListThingsInThingGroup action.
    /// </para>
    /// </remarks>
    public Task<ListThingsInThingGroupResponse> ListThingsInThingGroup(ListThingsInThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}/things"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [
                new Param("recursive", request.Recursive),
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
            JsonResponse.Create<ListThingsInThingGroupResponse>(),
            ListThingsInThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Remove Thing from Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveThingFromThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove the specified thing from the specified group.
    /// <para>
    /// You must specify either a thingGroupArn or a thingGroupName to identify the thing group and either a thingArn or a thingName to identify the thing to remove from the thing group.
    /// </para>
    /// <para>
    /// Requires permission to access the RemoveThingFromThingGroup action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveThingFromThingGroup(RemoveThingFromThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/removeThingFromThingGroup"),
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
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveThingFromThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Update Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a thing group.
    /// <para>
    /// Requires permission to access the UpdateThingGroup action.
    /// </para>
    /// </remarks>
    public Task<UpdateThingGroupResponse> UpdateThingGroup(UpdateThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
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
            JsonResponse.Create<UpdateThingGroupResponse>(),
            UpdateThingGroupError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Update Thing Groups for Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingGroupsForThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the groups to which the thing belongs.
    /// <para>
    /// Requires permission to access the UpdateThingGroupsForThing action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateThingGroupsForThing(UpdateThingGroupsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/updateThingGroupsForThing"),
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
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingGroupsForThingError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
