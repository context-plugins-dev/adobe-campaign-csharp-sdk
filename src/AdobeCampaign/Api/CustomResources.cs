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
using AdobeCampaign.Requests.CustomResources;

namespace AdobeCampaign.Api;

/// <summary>
/// Access custom resources defined in Campaign Standard, both profile-linked and standalone.
/// </summary>
public sealed class CustomResources
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomResources(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign List Non-profile Custom Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomResourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves records from a standalone custom resource not linked to profiles.
    /// </remarks>
    public Task<PaginatedResponse> ListCustomResources(ListCustomResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customResources/{cusResourceName}"),
            [new TemplateParam("cusResourceName", request.CusResourceName)],
            [
                new Param("_lineCount", request.LineCount),
                new Param("_lineStart", request.LineStart),
                new Param("_order", request.Order),
            ],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedResponse>(),
            ListCustomResourcesError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign List Profile-linked Custom Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfileLinkedCustomResourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves records from a profile-linked custom resource. Custom resources are defined with the cus prefix in Campaign Standard.
    /// </remarks>
    public Task<PaginatedResponse> ListProfileLinkedCustomResources(ListProfileLinkedCustomResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServicesExt/{cusResourceName}"),
            [new TemplateParam("cusResourceName", request.CusResourceName)],
            [
                new Param("_lineCount", request.LineCount),
                new Param("_lineStart", request.LineStart),
                new Param("_order", request.Order),
            ],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedResponse>(),
            ListProfileLinkedCustomResourcesError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
