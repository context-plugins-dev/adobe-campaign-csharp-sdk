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
using AdobeCampaign.Requests.Metadata;

namespace AdobeCampaign.Api;

/// <summary>
/// Discover resource schemas, fields, filters, and data policies for Campaign Standard resources.
/// </summary>
public sealed class Metadata
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Metadata(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Get Resource Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResourceMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves metadata for a Campaign Standard resource, including field definitions, data types, available filters, and data policies.
    /// </remarks>
    public Task<ResourceMetadata> GetResourceMetadata(GetResourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/resourceType/{resourceName}"),
            [new TemplateParam("resourceName", request.ResourceName)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResourceMetadata>(),
            GetResourceMetadataError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
