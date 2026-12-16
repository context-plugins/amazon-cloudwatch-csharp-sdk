using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonCloudwatch.Core;
using AmazonCloudwatch.Core.Exceptions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Core.Request;
using AmazonCloudwatch.Core.Response;
using AmazonCloudwatch.Errors;
using AmazonCloudwatch.Models;
using AmazonCloudwatch.Requests.Slo;

namespace AmazonCloudwatch.Api;

public sealed class Slo
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Slo(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateServiceLevelObjectiveOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateServiceLevelObjectiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a service level objective (SLO), which can help you ensure that your critical business operations are meeting customer expectations. Use SLOs to set and track specific target levels for the reliability and availability of your applications and services. SLOs use service level indicators (SLIs) to calculate whether the application is performing at the level that you want. Create an SLO to set a target for a service or operation’s availability or latency. CloudWatch measures this target frequently you can find whether it has been breached. The target performance quality that is defined for an SLO is the attainment goal. You can set SLO targets for your applications that are discovered by Application Signals, using critical metrics such as latency and availability. You can also set SLOs against any CloudWatch metric or math expression that produces a time series. You can't create an SLO for a service operation that was discovered by Application Signals until after that operation has reported standard metrics to Application Signals. When you create an SLO, you specify whether it is a period-based SLO or a request-based SLO. Each type of SLO has a different way of evaluating you
    /// </remarks>
    public Task<CreateServiceLevelObjectiveOutput> CreateServiceLevelObjective(CreateServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/slo"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateServiceLevelObjectiveOutput>(),
            CreateServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateServiceLevelObjectiveOutput"/> of <see cref="CreateServiceLevelObjectiveError"/> instance.</returns>
    /// <remarks>
    /// Creates a service level objective (SLO), which can help you ensure that your critical business operations are meeting customer expectations. Use SLOs to set and track specific target levels for the reliability and availability of your applications and services. SLOs use service level indicators (SLIs) to calculate whether the application is performing at the level that you want. Create an SLO to set a target for a service or operation’s availability or latency. CloudWatch measures this target frequently you can find whether it has been breached. The target performance quality that is defined for an SLO is the attainment goal. You can set SLO targets for your applications that are discovered by Application Signals, using critical metrics such as latency and availability. You can also set SLOs against any CloudWatch metric or math expression that produces a time series. You can't create an SLO for a service operation that was discovered by Application Signals until after that operation has reported standard metrics to Application Signals. When you create an SLO, you specify whether it is a period-based SLO or a request-based SLO. Each type of SLO has a different way of evaluating you
    /// </remarks>
    public Task<ApiResult<CreateServiceLevelObjectiveOutput, CreateServiceLevelObjectiveError>> CreateServiceLevelObjectiveAsResult(CreateServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/slo"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateServiceLevelObjectiveOutput>(),
            CreateServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteServiceLevelObjectiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified service level objective.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteServiceLevelObjective(DeleteServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/slo/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteServiceLevelObjectiveError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified service level objective.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteServiceLevelObjectiveError>> DeleteServiceLevelObjectiveAsResult(DeleteServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/slo/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetServiceLevelObjectiveOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServiceLevelObjectiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about one SLO created in the account.
    /// </remarks>
    public Task<GetServiceLevelObjectiveOutput> GetServiceLevelObjective(GetServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/slo/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServiceLevelObjectiveOutput>(),
            GetServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetServiceLevelObjectiveOutput"/> of <see cref="GetServiceLevelObjectiveError"/> instance.</returns>
    /// <remarks>
    /// Returns information about one SLO created in the account.
    /// </remarks>
    public Task<ApiResult<GetServiceLevelObjectiveOutput, GetServiceLevelObjectiveError>> GetServiceLevelObjectiveAsResult(GetServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/slo/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServiceLevelObjectiveOutput>(),
            GetServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Service Level Objectives
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceLevelObjectivesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListServiceLevelObjectives2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of SLOs created in this account.
    /// </remarks>
    public Task<ListServiceLevelObjectivesOutput> ListServiceLevelObjectives2(ListServiceLevelObjectives2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/slos"),
            [],
            [
                new Param("OperationName", request.OperationName),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
                new Param("IncludeLinkedAccounts", request.IncludeLinkedAccounts),
                new Param("SloOwnerAwsAccountId", request.SloOwnerAwsAccountId),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListServiceLevelObjectivesOutput>(),
            ListServiceLevelObjectives2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Service Level Objectives
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListServiceLevelObjectivesOutput"/> of <see cref="ListServiceLevelObjectives2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of SLOs created in this account.
    /// </remarks>
    public Task<ApiResult<ListServiceLevelObjectivesOutput, ListServiceLevelObjectives2Error>> ListServiceLevelObjectives2AsResult(ListServiceLevelObjectives2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/slos"),
            [],
            [
                new Param("OperationName", request.OperationName),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
                new Param("IncludeLinkedAccounts", request.IncludeLinkedAccounts),
                new Param("SloOwnerAwsAccountId", request.SloOwnerAwsAccountId),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListServiceLevelObjectivesOutput>(),
            ListServiceLevelObjectives2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateServiceLevelObjectiveOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateServiceLevelObjectiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing service level objective (SLO). If you omit parameters, the previous values of those parameters are retained. You cannot change from a period-based SLO to a request-based SLO, or change from a request-based SLO to a period-based SLO.
    /// </remarks>
    public Task<UpdateServiceLevelObjectiveOutput> UpdateServiceLevelObjective(UpdateServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/slo/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateServiceLevelObjectiveOutput>(),
            UpdateServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Service Level Objective
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateServiceLevelObjectiveOutput"/> of <see cref="UpdateServiceLevelObjectiveError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing service level objective (SLO). If you omit parameters, the previous values of those parameters are retained. You cannot change from a period-based SLO to a request-based SLO, or change from a request-based SLO to a period-based SLO.
    /// </remarks>
    public Task<ApiResult<UpdateServiceLevelObjectiveOutput, UpdateServiceLevelObjectiveError>> UpdateServiceLevelObjectiveAsResult(UpdateServiceLevelObjectiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/slo/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateServiceLevelObjectiveOutput>(),
            UpdateServiceLevelObjectiveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
