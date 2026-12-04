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
using AdobeCampaign.Requests.OrganizationalUnits;

namespace AdobeCampaign.Api;

/// <summary>
/// Retrieve organizational unit structures used for access control and data partitioning.
/// </summary>
public sealed class OrganizationalUnits
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OrganizationalUnits(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign List Organizational Units
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedOrgUnitResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOrgUnitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the list of organizational units used for access control and data partitioning.
    /// </remarks>
    public Task<PaginatedOrgUnitResponse> ListOrgUnits(ListOrgUnitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServicesExt/orgUnitBase"),
            [],
            [new Param("_lineCount", request.LineCount), new Param("_lineStart", request.LineStart)],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedOrgUnitResponse>(),
            ListOrgUnitsError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
