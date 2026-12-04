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
using AdobeCampaign.Requests.MarketingHistoryApi;

namespace AdobeCampaign.Api;

/// <summary>
/// Retrieve marketing event history for profiles including delivery logs and mirror page links.
/// </summary>
public sealed class MarketingHistoryApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MarketingHistoryApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Get Marketing History for a Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MarketingHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMarketingHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the marketing event history for a specific profile, including delivery logs and mirror page links.
    /// </remarks>
    public Task<MarketingHistory> GetMarketingHistory(GetMarketingHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/history/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MarketingHistory>(),
            GetMarketingHistoryError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
