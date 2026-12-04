<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataManagement — operations

Accessor: `client.DataManagement` · Source: `src/AdobeCampaign/Api/DataManagement.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SessionWrite

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `SessionWrite(SessionWriteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SessionWriteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SessionWriteRequest` | `src/AdobeCampaign/Requests/DataManagement/SessionWriteRequest.cs` |
| `SoapAction` | `src/AdobeCampaign/Models/Enums/SoapAction.cs` |
| `SessionWriteError` | `src/AdobeCampaign/Errors/SessionWriteError.cs` |

### SessionWriteCollection

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `SessionWriteCollection(SessionWriteCollectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SessionWriteCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SessionWriteCollectionRequest` | `src/AdobeCampaign/Requests/DataManagement/SessionWriteCollectionRequest.cs` |
| `SoapActionSessionWriteCollection` | `src/AdobeCampaign/Models/Enums/SoapActionSessionWriteCollection.cs` |
| `SessionWriteCollectionError` | `src/AdobeCampaign/Errors/SessionWriteCollectionError.cs` |

