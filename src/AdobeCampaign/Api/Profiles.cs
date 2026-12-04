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
using AdobeCampaign.Requests.Profiles;

namespace AdobeCampaign.Api;

/// <summary>
/// Manage recipient profiles including creation, retrieval, update, and deletion of contact records.
/// </summary>
public sealed class Profiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Profiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adobe Campaign Create a Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Profile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new recipient profile with the provided attributes.
    /// </remarks>
    public Task<Profile> CreateProfile(CreateProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/profile"),
            [],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Profile>(),
            CreateProfileError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Delete a Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specific recipient profile by its PKEY identifier.
    /// </remarks>
    public Task DeleteProfile(DeleteProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/profile/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteProfileError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Get a Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Profile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a specific recipient profile by its PKEY identifier.
    /// </remarks>
    public Task<Profile> GetProfile(GetProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/profile/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Profile>(),
            GetProfileError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign List Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of recipient profiles. Supports filtering, sorting, and pagination through query parameters.
    /// </remarks>
    public Task<PaginatedProfileResponse> ListProfiles(ListProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/profile"),
            [],
            [
                new Param("_lineCount", request.LineCount),
                new Param("_lineStart", request.LineStart),
                new Param("_order", request.Order),
                new Param("_forcePagination", request.ForcePagination),
            ],
            [new HeaderParam("X-Api-Key", request.XApiKey)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedProfileResponse>(),
            ListProfilesError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Adobe Campaign Update a Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Profile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates a recipient profile with the provided attributes.
    /// </remarks>
    public Task<Profile> UpdateProfile(UpdateProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profileAndServices/profile/{PKEY}"),
            [new TemplateParam("PKEY", request.Pkey)],
            [],
            [new HeaderParam("X-Api-Key", request.XApiKey), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Profile>(),
            UpdateProfileError.Response,
            AuthScheme.All(_auth.BearerAuth, _auth.ApiKeyAuth),
            requestOptions,
            cancellationToken);
}
