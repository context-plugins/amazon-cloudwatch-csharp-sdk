using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonCloudwatch.Core;
using AmazonCloudwatch.Core.Exceptions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Core.Request;
using AmazonCloudwatch.Core.Response;
using AmazonCloudwatch.Errors;
using AmazonCloudwatch.Models;
using AmazonCloudwatch.Requests.PolicyApi;

namespace AmazonCloudwatch.Api;

public sealed class PolicyApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PolicyApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Resource Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteResourcePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteResourcePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the association of a resource-based policy from an app monitor.
    /// </remarks>
    public Task<DeleteResourcePolicyResponse> DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchAppmonitorApi("/appmonitor/{Name}/policy"),
            [new TemplateParam("Name", request.Name)],
            [new Param("policyRevisionId", request.PolicyRevisionId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteResourcePolicyResponse>(),
            DeleteResourcePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Resource Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteResourcePolicyResponse"/> of <see cref="DeleteResourcePolicyError"/> instance.</returns>
    /// <remarks>
    /// Removes the association of a resource-based policy from an app monitor.
    /// </remarks>
    public Task<ApiResult<DeleteResourcePolicyResponse, DeleteResourcePolicyError>> DeleteResourcePolicyAsResult(DeleteResourcePolicyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchAppmonitorApi("/appmonitor/{Name}/policy"),
            [new TemplateParam("Name", request.Name)],
            [new Param("policyRevisionId", request.PolicyRevisionId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteResourcePolicyResponse>(),
            DeleteResourcePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourcePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourcePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Use this operation to retrieve information about a resource-based policy that is attached to an app monitor.
    /// </remarks>
    public Task<GetResourcePolicyResponse> GetResourcePolicy(GetResourcePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchAppmonitorApi("/appmonitor/{Name}/policy"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourcePolicyResponse>(),
            GetResourcePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetResourcePolicyResponse"/> of <see cref="GetResourcePolicyError"/> instance.</returns>
    /// <remarks>
    /// Use this operation to retrieve information about a resource-based policy that is attached to an app monitor.
    /// </remarks>
    public Task<ApiResult<GetResourcePolicyResponse, GetResourcePolicyError>> GetResourcePolicyAsResult(GetResourcePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchAppmonitorApi("/appmonitor/{Name}/policy"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourcePolicyResponse>(),
            GetResourcePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Resource Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RumPutResourcePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutResourcePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Use this operation to assign a resource-based policy to a CloudWatch RUM app monitor to control access to it. Each app monitor can have one resource-based policy. The maximum size of the policy is 4 KB. To learn more about using resource policies with RUM, see Using resource-based policies with CloudWatch RUM.
    /// </remarks>
    public Task<RumPutResourcePolicyResponse> PutResourcePolicy(PutResourcePolicyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchAppmonitorApi("/appmonitor/{Name}/policy"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RumPutResourcePolicyResponse>(),
            PutResourcePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Resource Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RumPutResourcePolicyResponse"/> of <see cref="PutResourcePolicyError"/> instance.</returns>
    /// <remarks>
    /// Use this operation to assign a resource-based policy to a CloudWatch RUM app monitor to control access to it. Each app monitor can have one resource-based policy. The maximum size of the policy is 4 KB. To learn more about using resource policies with RUM, see Using resource-based policies with CloudWatch RUM.
    /// </remarks>
    public Task<ApiResult<RumPutResourcePolicyResponse, PutResourcePolicyError>> PutResourcePolicyAsResult(PutResourcePolicyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchAppmonitorApi("/appmonitor/{Name}/policy"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RumPutResourcePolicyResponse>(),
            PutResourcePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
