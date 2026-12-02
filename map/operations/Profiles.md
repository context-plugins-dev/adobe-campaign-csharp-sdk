<!-- Generated file — do not edit; regenerated with the SDK. -->

# Profiles — operations

Accessor: `client.Profiles` · Source: `src/AdobeCampaign/Api/Profiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProfile

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `CreateProfile(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XApiKey`, `Body`
- **Returns**: `Profile`
- **Error**: `ApiException<CreateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProfileRequest` | `src/AdobeCampaign/Requests/Profiles/CreateProfileRequest.cs` |
| `ProfileCreate` | `src/AdobeCampaign/Models/ProfileCreate.cs` |
| `Profile` | `src/AdobeCampaign/Models/Profile.cs` |
| `CreateProfileError` | `src/AdobeCampaign/Errors/CreateProfileError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### DeleteProfile

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `DeleteProfile(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfileRequest` | `src/AdobeCampaign/Requests/Profiles/DeleteProfileRequest.cs` |
| `DeleteProfileError` | `src/AdobeCampaign/Errors/DeleteProfileError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### GetProfile

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`
- **Returns**: `Profile`
- **Error**: `ApiException<GetProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileRequest` | `src/AdobeCampaign/Requests/Profiles/GetProfileRequest.cs` |
| `Profile` | `src/AdobeCampaign/Models/Profile.cs` |
| `GetProfileError` | `src/AdobeCampaign/Errors/GetProfileError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### ListProfiles

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `ListProfiles(ListProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XApiKey`
- **Query params (wire ← C#)**: `_lineCount` ← `LineCount`, `_lineStart` ← `LineStart`, `_order` ← `Order`, `_forcePagination` ← `ForcePagination`
- **Returns**: `PaginatedProfileResponse`
- **Error**: `ApiException<ListProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfilesRequest` | `src/AdobeCampaign/Requests/Profiles/ListProfilesRequest.cs` |
| `PaginatedProfileResponse` | `src/AdobeCampaign/Models/PaginatedProfileResponse.cs` |
| `ListProfilesError` | `src/AdobeCampaign/Errors/ListProfilesError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### UpdateProfile

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `UpdateProfile(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`, `Body`
- **Returns**: `Profile`
- **Error**: `ApiException<UpdateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProfileRequest` | `src/AdobeCampaign/Requests/Profiles/UpdateProfileRequest.cs` |
| `ProfileUpdate` | `src/AdobeCampaign/Models/ProfileUpdate.cs` |
| `Profile` | `src/AdobeCampaign/Models/Profile.cs` |
| `UpdateProfileError` | `src/AdobeCampaign/Errors/UpdateProfileError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

