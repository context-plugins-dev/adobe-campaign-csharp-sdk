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
using AdobeCampaign.Requests.Delivery;

namespace AdobeCampaign.Api;

/// <summary>
/// Prepare and submit message deliveries including email, SMS, and push notifications.
/// </summary>
public sealed class Delivery
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Delivery(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Prepare and Start a Delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeliveryPrepareAndStartError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Prepares and immediately starts sending a delivery. Combines the preparation (target calculation, personalization) and sending steps. SOAP Action: nms:delivery#PrepareAndStart
    /// </remarks>
    public Task DeliveryPrepareAndStart(DeliveryPrepareAndStartRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/nms-delivery/PrepareAndStart"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeliveryPrepareAndStartError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Submit a Delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitDeliveryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits a delivery for processing. The delivery must be in a valid state for submission. SOAP Action: nms:delivery#SubmitDelivery
    /// </remarks>
    public Task SubmitDelivery(SubmitDeliveryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/nms-delivery/SubmitDelivery"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SubmitDeliveryError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);
}
