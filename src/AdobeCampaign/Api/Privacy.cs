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
using AdobeCampaign.Requests.Privacy;

namespace AdobeCampaign.Api;

/// <summary>
/// Create GDPR and CCPA privacy access and deletion requests for data subject compliance.
/// </summary>
public sealed class Privacy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Privacy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Create a Privacy Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PrivacyRequestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePrivacyRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a GDPR or CCPA privacy request for data access or deletion. Supports both access requests (retrieve all data for a data subject) and delete requests (remove all data for a data subject).
    /// </remarks>
    public Task<PrivacyRequestResponse> CreatePrivacyRequest(CreatePrivacyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/privacy/privacyTool"),
            [],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PrivacyRequestResponse>(),
            CreatePrivacyRequestError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
