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
using AdobeCampaign.Requests.TransactionalMessages;

namespace AdobeCampaign.Api;

/// <summary>
/// Trigger and monitor transactional messages across email, SMS, and push notification channels.
/// </summary>
public sealed class TransactionalMessages
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TransactionalMessages(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Get Transactional Event Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TransactionalEventStatus"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTransactionalEventStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current processing status of a previously triggered transactional event. Statuses include pending, processing, processed, deliveryFailed, routingFailed, targetingFailed, tooOld, and ignored.
    /// </remarks>
    public Task<TransactionalEventStatus> GetTransactionalEventStatus(GetTransactionalEventStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/{transactionalAPI}/{eventID}"),
            [
                new TemplateParam("transactionalAPI", request.TransactionalApi),
                new TemplateParam("eventID", request.EventId),
            ],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TransactionalEventStatus>(),
            GetTransactionalEventStatusError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Trigger a Transactional Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TransactionalEventResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TriggerTransactionalEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a transactional event to trigger a personalized message. The transactionalAPI path segment corresponds to the event configuration name. Events are processed asynchronously and support email, SMS, and push notification channels.
    /// </remarks>
    public Task<TransactionalEventResponse> TriggerTransactionalEvent(TriggerTransactionalEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/{transactionalAPI}/{eventID}"),
            [
                new TemplateParam("transactionalAPI", request.TransactionalApi),
                new TemplateParam("eventID", request.EventId),
            ],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TransactionalEventResponse>(),
            TriggerTransactionalEventError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
