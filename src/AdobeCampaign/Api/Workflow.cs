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
using AdobeCampaign.Requests.Workflow;

namespace AdobeCampaign.Api;

/// <summary>
/// Start, stop, and signal workflows. PostEvent sends asynchronous signals to trigger workflow transitions.
/// </summary>
public sealed class Workflow
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Workflow(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Post an Event Signal to a Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WorkflowPostEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends an asynchronous signal event to a workflow, triggering a transition from an external signal activity. Can include parameters passed as XML variables. SOAP Action: xtk:workflow#PostEvent
    /// </remarks>
    public Task WorkflowPostEvent(WorkflowPostEventOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/xtk-workflow/PostEvent"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            WorkflowPostEventError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Start a Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WorkflowStartError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a workflow by its internal ID. The workflow must be in a stopped state. SOAP Action: xtk:workflow#Start
    /// </remarks>
    public Task WorkflowStart(WorkflowStartRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/xtk-workflow/Start"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            WorkflowStartError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Stop a Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WorkflowStopError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a running workflow by its internal ID. SOAP Action: xtk:workflow#Stop
    /// </remarks>
    public Task WorkflowStop(WorkflowStopRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/xtk-workflow/Stop"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            WorkflowStopError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);
}
