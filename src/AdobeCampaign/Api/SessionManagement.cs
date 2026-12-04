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
using AdobeCampaign.Requests.SessionManagement;

namespace AdobeCampaign.Api;

/// <summary>
/// Authenticate and manage server sessions. Logon returns session and security tokens required for all subsequent API calls.
/// </summary>
public sealed class SessionManagement
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SessionManagement(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Authenticate and Create a Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SessionLogonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Authenticates with username and password credentials and returns session and security tokens. These tokens must be passed as cookie (__sessiontoken) and header (X-Security-Token) on all subsequent requests. SOAP Action: xtk:session#Logon
    /// </remarks>
    public Task SessionLogon(SessionLogonOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/xtk-session/Logon"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SessionLogonError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Terminate a Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SessionLogoutError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invalidates the current session and security tokens. SOAP Action: xtk:session#Logout
    /// </remarks>
    public Task SessionLogout(SessionLogoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdobeCampaignClassicDataManagementApi("/nl/jsp/soaprouter.jsp/xtk-session/Logout"),
            [],
            [],
            [new HeaderParam("SOAPAction", request.SoapAction), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SessionLogoutError.Response,
            _auth.SessionToken,
            requestOptions,
            cancellationToken);
}
