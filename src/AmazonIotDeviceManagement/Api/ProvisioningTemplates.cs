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
using AmazonIotDeviceManagement.Requests.ProvisioningTemplates;

namespace AmazonIotDeviceManagement.Api;

public sealed class ProvisioningTemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProvisioningTemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon IoT Device Management Create Provisioning Claim
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisioningClaimResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningClaimError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a provisioning claim.
    /// <para>
    /// Requires permission to access the CreateProvisioningClaim action.
    /// </para>
    /// </remarks>
    public Task<CreateProvisioningClaimResponse> CreateProvisioningClaim(CreateProvisioningClaimRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/provisioning-claim"),
            [new TemplateParam("templateName", request.TemplateName)],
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
            EmptyBody.Instance,
            JsonResponse.Create<CreateProvisioningClaimResponse>(),
            CreateProvisioningClaimError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Create Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisioningTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a provisioning template.
    /// <para>
    /// Requires permission to access the CreateProvisioningTemplate action.
    /// </para>
    /// </remarks>
    public Task<CreateProvisioningTemplateResponse> CreateProvisioningTemplate(CreateProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates"),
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
            JsonResponse.Create<CreateProvisioningTemplateResponse>(),
            CreateProvisioningTemplateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Create Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisioningTemplateVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of a provisioning template.
    /// <para>
    /// Requires permission to access the CreateProvisioningTemplateVersion action.
    /// </para>
    /// </remarks>
    public Task<CreateProvisioningTemplateVersionResponse> CreateProvisioningTemplateVersion(CreateProvisioningTemplateVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("setAsDefault", request.SetAsDefault)],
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
            JsonResponse.Create<CreateProvisioningTemplateVersionResponse>(),
            CreateProvisioningTemplateVersionError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Delete Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a provisioning template.
    /// <para>
    /// Requires permission to access the DeleteProvisioningTemplate action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProvisioningTemplate(DeleteProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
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
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProvisioningTemplateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Delete Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProvisioningTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a provisioning template version.
    /// <para>
    /// Requires permission to access the DeleteProvisioningTemplateVersion action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProvisioningTemplateVersion(DeleteProvisioningTemplateVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions/{versionId}"),
            [
                new TemplateParam("templateName", request.TemplateName),
                new TemplateParam("versionId", request.VersionId),
            ],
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
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProvisioningTemplateVersionError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Describe Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeProvisioningTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a provisioning template.
    /// <para>
    /// Requires permission to access the DescribeProvisioningTemplate action.
    /// </para>
    /// </remarks>
    public Task<DescribeProvisioningTemplateResponse> DescribeProvisioningTemplate(DescribeProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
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
            JsonResponse.Create<DescribeProvisioningTemplateResponse>(),
            DescribeProvisioningTemplateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Describe Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeProvisioningTemplateVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeProvisioningTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a provisioning template version.
    /// <para>
    /// Requires permission to access the DescribeProvisioningTemplateVersion action.
    /// </para>
    /// </remarks>
    public Task<DescribeProvisioningTemplateVersionResponse> DescribeProvisioningTemplateVersion(DescribeProvisioningTemplateVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions/{versionId}"),
            [
                new TemplateParam("templateName", request.TemplateName),
                new TemplateParam("versionId", request.VersionId),
            ],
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
            JsonResponse.Create<DescribeProvisioningTemplateVersionResponse>(),
            DescribeProvisioningTemplateVersionError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List Provisioning Template Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProvisioningTemplateVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProvisioningTemplateVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of provisioning template versions.
    /// <para>
    /// Requires permission to access the ListProvisioningTemplateVersions action.
    /// </para>
    /// </remarks>
    public Task<ListProvisioningTemplateVersionsResponse> ListProvisioningTemplateVersions(ListProvisioningTemplateVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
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
            JsonResponse.Create<ListProvisioningTemplateVersionsResponse>(),
            ListProvisioningTemplateVersionsError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management List Provisioning Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProvisioningTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProvisioningTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the provisioning templates in your Amazon Web Services account.
    /// <para>
    /// Requires permission to access the ListProvisioningTemplates action.
    /// </para>
    /// </remarks>
    public Task<ListProvisioningTemplatesResponse> ListProvisioningTemplates(ListProvisioningTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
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
            JsonResponse.Create<ListProvisioningTemplatesResponse>(),
            ListProvisioningTemplatesError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon IoT Device Management Update Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a provisioning template.
    /// <para>
    /// Requires permission to access the UpdateProvisioningTemplate action.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateProvisioningTemplate(UpdateProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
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
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateProvisioningTemplateError.Response,
            _auth.Hmac,
            requestOptions,
            cancellationToken);
}
