using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AdobeCampaign.Core;
using AdobeCampaign.Core.Authentication;
using AdobeCampaign.Core.Exceptions;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Core.Request;
using AdobeCampaign.Core.Response;
using AdobeCampaign.Errors;
using AdobeCampaign.Models;
using AdobeCampaign.Requests.ProfileAndServices;

namespace AdobeCampaign.Api;

public sealed class ProfileAndServices
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProfileAndServices(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Create a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Service"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateServiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new subscription service.
    /// </remarks>
    public Task<Service> CreateService(CreateServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/service"),
            [],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Service>(),
            CreateServiceError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Delete a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteServiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specific subscription service by its PKEY identifier.
    /// </remarks>
    public Task DeleteService(DeleteServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/service/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteServiceError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Get a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Service"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a specific subscription service by its PKEY identifier.
    /// </remarks>
    public Task<Service> GetService(GetServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/service/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Service>(),
            GetServiceError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign List Services
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedServiceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListServicesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of subscription services.
    /// </remarks>
    public Task<PaginatedServiceResponse> ListServices(ListServicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/service"),
            [],
            [
                new Param("_lineCount", request.LineCount),
                new Param("_lineStart", request.LineStart),
                new Param("_order", request.Order),
            ],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedServiceResponse>(),
            ListServicesError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Update a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Service"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateServiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates a subscription service with the provided attributes.
    /// </remarks>
    public Task<Service> UpdateService(UpdateServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/service/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Service>(),
            UpdateServiceError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
