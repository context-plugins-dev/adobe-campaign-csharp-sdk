<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProfileAndServices — operations

Accessor: `client.ProfileAndServices` · Source: `src/AdobeCampaign/Api/ProfileAndServices.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `CreateService(CreateServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XApiKey`, `Body`
- **Returns**: `Service`
- **Error**: `ApiException<CreateServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceRequest` | `src/AdobeCampaign/Requests/ProfileAndServices/CreateServiceRequest.cs` |
| `ServiceCreate` | `src/AdobeCampaign/Models/ServiceCreate.cs` |
| `Service` | `src/AdobeCampaign/Models/Service.cs` |
| `CreateServiceError` | `src/AdobeCampaign/Errors/CreateServiceError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### DeleteService

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `DeleteService(DeleteServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceRequest` | `src/AdobeCampaign/Requests/ProfileAndServices/DeleteServiceRequest.cs` |
| `DeleteServiceError` | `src/AdobeCampaign/Errors/DeleteServiceError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### GetService

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `GetService(GetServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`
- **Returns**: `Service`
- **Error**: `ApiException<GetServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceRequest` | `src/AdobeCampaign/Requests/ProfileAndServices/GetServiceRequest.cs` |
| `Service` | `src/AdobeCampaign/Models/Service.cs` |
| `GetServiceError` | `src/AdobeCampaign/Errors/GetServiceError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### ListServices

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `ListServices(ListServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XApiKey`
- **Query params (wire ← C#)**: `_lineCount` ← `LineCount`, `_lineStart` ← `LineStart`, `_order` ← `Order`
- **Returns**: `PaginatedServiceResponse`
- **Error**: `ApiException<ListServicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServicesRequest` | `src/AdobeCampaign/Requests/ProfileAndServices/ListServicesRequest.cs` |
| `PaginatedServiceResponse` | `src/AdobeCampaign/Models/PaginatedServiceResponse.cs` |
| `ListServicesError` | `src/AdobeCampaign/Errors/ListServicesError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### UpdateService

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `UpdateService(UpdateServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`, `Body`
- **Returns**: `Service`
- **Error**: `ApiException<UpdateServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceRequest` | `src/AdobeCampaign/Requests/ProfileAndServices/UpdateServiceRequest.cs` |
| `ServiceUpdate` | `src/AdobeCampaign/Models/ServiceUpdate.cs` |
| `Service` | `src/AdobeCampaign/Models/Service.cs` |
| `UpdateServiceError` | `src/AdobeCampaign/Errors/UpdateServiceError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

