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
using AdobeCampaign.Requests.SubscriptionsApi;

namespace AdobeCampaign.Api;

/// <summary>
/// Subscribe and unsubscribe profiles to and from services.
/// </summary>
public sealed class SubscriptionsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SubscriptionsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Subscribe a Profile to a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubscribeProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Subscribes a profile to a subscription service by providing the service PKEY in the request body.
    /// </remarks>
    public Task SubscribeProfile(SubscribeProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/profile/{PKEY}/subscriptions"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            SubscribeProfileError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Unsubscribe a Profile from a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnsubscribeProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a profile subscription from a service.
    /// </remarks>
    public Task UnsubscribeProfile(UnsubscribeProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/service/{servicePKEY}/subscriptions/{profilePKEY}"),
            [
                new TemplateParam("servicePKEY", request.ServicePkey),
                new TemplateParam("profilePKEY", request.ProfilePkey),
            ],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UnsubscribeProfileError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
