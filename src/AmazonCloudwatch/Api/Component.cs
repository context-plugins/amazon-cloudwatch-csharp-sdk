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
using AmazonCloudwatch.Requests.Component;

namespace AmazonCloudwatch.Api;

public sealed class Component
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Component(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateComponentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom component by grouping similar standalone instances to monitor.
    /// </remarks>
    public Task CreateComponent(CreateComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchApplicationApi("/#CreateComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            CreateComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="CreateComponentError"/> instance.</returns>
    /// <remarks>
    /// Creates a custom component by grouping similar standalone instances to monitor.
    /// </remarks>
    public Task<ApiResult<VoidResponse, CreateComponentError>> CreateComponentAsResult(CreateComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchApplicationApi("/#CreateComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            CreateComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteComponentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Ungroups a custom component. When you ungroup custom components, all applicable monitors that are set up for the component are removed and the instances revert to their standalone status.
    /// </remarks>
    public Task DeleteComponent(DeleteComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchApplicationApi("/#DeleteComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteComponentError"/> instance.</returns>
    /// <remarks>
    /// Ungroups a custom component. When you ungroup custom components, all applicable monitors that are set up for the component are removed and the instances revert to their standalone status.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteComponentError>> DeleteComponentAsResult(DeleteComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchApplicationApi("/#DeleteComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeComponentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a component and lists the resources that are grouped together in a component.
    /// </remarks>
    public Task DescribeComponent(DescribeComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchApplicationApi("/#DescribeComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DescribeComponentError"/> instance.</returns>
    /// <remarks>
    /// Describes a component and lists the resources that are grouped together in a component.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DescribeComponentError>> DescribeComponentAsResult(DescribeComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchApplicationApi("/#DescribeComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Components
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListComponentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the auto-grouped, standalone, and custom components of the application.
    /// </remarks>
    public Task ListComponents(ListComponentsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchApplicationApi("/#ListComponents"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListComponentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Components
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="ListComponentsError"/> instance.</returns>
    /// <remarks>
    /// Lists the auto-grouped, standalone, and custom components of the application.
    /// </remarks>
    public Task<ApiResult<VoidResponse, ListComponentsError>> ListComponentsAsResult(ListComponentsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchApplicationApi("/#ListComponents"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListComponentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateComponentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the custom component name and/or the list of resources that make up the component.
    /// </remarks>
    public Task UpdateComponent(UpdateComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonCloudWatchApplicationApi("/#UpdateComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UpdateComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Component
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="UpdateComponentError"/> instance.</returns>
    /// <remarks>
    /// Updates the custom component name and/or the list of resources that make up the component.
    /// </remarks>
    public Task<ApiResult<VoidResponse, UpdateComponentError>> UpdateComponentAsResult(UpdateComponentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonCloudWatchApplicationApi("/#UpdateComponent"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UpdateComponentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
