using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AdobeCampaign.Core;
using AdobeCampaign.Core.Exceptions;
using AdobeCampaign.Core.Models;
using AdobeCampaign.Core.Request;
using AdobeCampaign.Core.Response;
using AdobeCampaign.Errors;
using AdobeCampaign.Requests.Subscription;

namespace AdobeCampaign.Api;

/// <summary>
/// Subscribe and unsubscribe recipients to and from information services.
/// </summary>
public sealed class Subscription
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Subscription(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Subscribe a Recipient to a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubscribeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Subscribes a recipient to an information service. Requires the service name and a recipient DOM element. SOAP Action: nms:subscription#Subscribe
    /// </remarks>
    public Task Subscribe(SubscribeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/nms-subscription/Subscribe"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SubscribeError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Unsubscribe a Recipient from a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnsubscribeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Unsubscribes a recipient from an information service. SOAP Action: nms:subscription#Unsubscribe
    /// </remarks>
    public Task Unsubscribe(UnsubscribeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/nms-subscription/Unsubscribe"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UnsubscribeError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);
}
