<!-- Generated file — do not edit; regenerated with the SDK. -->

# SessionManagement — operations

Accessor: `client.SessionManagement` · Source: `src/AdobeCampaign/Api/SessionManagement.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SessionLogon

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Signature**: `SessionLogon(SessionLogonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SessionLogonError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SessionLogonOperationRequest` | `src/AdobeCampaign/Requests/SessionManagement/SessionLogonOperationRequest.cs` |
| `SoapActionAdobeCampaignClassicSessionManagementApi` | `src/AdobeCampaign/Models/Enums/SoapActionAdobeCampaignClassicSessionManagementApi.cs` |
| `SessionLogonError` | `src/AdobeCampaign/Errors/SessionLogonError.cs` |

### SessionLogout

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `SessionLogout(SessionLogoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SessionLogoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SessionLogoutRequest` | `src/AdobeCampaign/Requests/SessionManagement/SessionLogoutRequest.cs` |
| `SoapAction1AdobeCampaignClassicSessionManagementApi` | `src/AdobeCampaign/Models/Enums/SoapAction1AdobeCampaignClassicSessionManagementApi.cs` |
| `SessionLogoutError` | `src/AdobeCampaign/Errors/SessionLogoutError.cs` |

